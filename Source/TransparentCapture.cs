using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShaderStripMod
{
    public sealed partial class ShaderStripMod
    {
        internal bool pendingTransparentPngCapture;
        internal bool transparentPngIncludeHud;
        private string lastTransparentPngPath = "";
        private string lastTransparentPngMessage = "";
        private float lastTransparentPngMessageTime = -100f;

        private void SetTransparentPngMessage(string message)
        {
            lastTransparentPngMessage = message ?? "";
            lastTransparentPngMessageTime = Time.unscaledTime;
        }

        private static readonly HashSet<string> TransparentCaptureSuppressedCameraEffects = new HashSet<string>(StringComparer.Ordinal)
        {
            "BloomOptimized",
            "BloomAndFlares",
            "NoiseAndGrain",
            "FastBlur",
            "BlurOptimized",
            "Blur",
            "BrightnessEffect",
            "VignetteAndChromaticAberration"
        };

        internal void RequestTransparentPngCapture()
        {
            if (!initialized)
            {
                return;
            }

            if (IsMenuScene(GetActiveSceneName()))
            {
                SetTransparentPngMessage(UiText("Enter a gameplay scene to capture a transparent PNG."));
                return;
            }

            pendingTransparentPngCapture = true;
            SetTransparentPngMessage(UiText("Capturing transparent PNG..."));
        }

        internal void ProcessPendingTransparentPngCapture()
        {
            if (!pendingTransparentPngCapture)
            {
                return;
            }

            pendingTransparentPngCapture = false;
            if (!initialized || IsMenuScene(GetActiveSceneName()))
            {
                SetTransparentPngMessage(UiText("Enter a gameplay scene to capture a transparent PNG."));
                return;
            }

            Camera world = GetGameplayWorldCamera(Camera.allCameras);
            if (world == null)
            {
                SetTransparentPngMessage(UiText("No active gameplay camera found for transparent PNG capture."));
                return;
            }

            int width = TransparentCapturePolicy.ClampDimension(Screen.width);
            int height = TransparentCapturePolicy.ClampDimension(Screen.height);
            transparentPngCaptureInProgress = true;

            Camera detachedImageCamera = imageCamera;
            bool detachImageBuffer = imageDrawBuffer != null && detachedImageCamera != null;
            Camera detachedCompositionCamera = compositionBufferCamera;
            bool detachCompositionBuffer = compositionActive && compositionBuffer != null && detachedCompositionCamera != null;

            RenderTexture previousWorldTarget = world.targetTexture;
            CameraClearFlags previousWorldClearFlags = world.clearFlags;
            Color previousWorldBackground = world.backgroundColor;
            Rect previousWorldRect = world.rect;
            int previousWorldMask = world.cullingMask;

            tk2dCamera worldTk2d = world.GetComponent<tk2dCamera>();
            bool restoreWorldTk2d = worldTk2d != null && !worldTk2d.viewportClippingEnabled;
            Rect previousWorldTk2dRect = restoreWorldTk2d ? worldTk2d.CameraSettings.rect : default(Rect);

            List<Behaviour> disabledEffects = TemporarilyDisableTransparentUnsafeCameraEffects(world);
            RenderTexture previousActiveRt = RenderTexture.active;
            RenderTexture rt = null;
            Texture2D captured = null;

            try
            {
                if (detachImageBuffer)
                {
                    try { detachedImageCamera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, imageDrawBuffer); }
                    catch (Exception) { detachImageBuffer = false; }
                }

                if (detachCompositionBuffer)
                {
                    try { detachedCompositionCamera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, compositionBuffer); }
                    catch (Exception) { detachCompositionBuffer = false; }
                }

                if (gameplayIsolationEnabled)
                {
                    SyncPreservedRendererDraws();
                }

                rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
                world.targetTexture = rt;
                world.clearFlags = CameraClearFlags.SolidColor;
                world.backgroundColor = new Color(0f, 0f, 0f, 0f);
                world.rect = new Rect(0f, 0f, 1f, 1f);
                if (restoreWorldTk2d)
                {
                    worldTk2d.CameraSettings.rect = new Rect(0f, 0f, 1f, 1f);
                }

                world.Render();

                if (TransparentCapturePolicy.ResolveIncludeHud(semanticCaptureFlags.ShowHud, transparentPngIncludeHud))
                {
                    RenderHudToTransparentTarget(world, rt);
                }

                RenderTexture.active = rt;
                captured = new Texture2D(width, height, TextureFormat.RGBA32, false);
                captured.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
                captured.Apply(false, false);

                byte[] pngBytes = captured.EncodeToPNG();
                string directory = EnsureExportDirectory();
                string fileName = TransparentCapturePolicy.BuildFileName(GetActiveSceneName(), DateTime.Now);
                string pngPath = GetUniqueFilePath(Path.Combine(directory, fileName));
                File.WriteAllBytes(pngPath, pngBytes);

                lastTransparentPngPath = pngPath;
                SetTransparentPngMessage(UiText("Transparent PNG saved: ") + Path.GetFileName(pngPath));
                Log("ShaderStripMod transparent PNG saved: " + pngPath);
            }
            catch (Exception ex)
            {
                SetTransparentPngMessage(UiText("Could not save transparent PNG: ") + ex.Message);
                Log("ShaderStripMod transparent PNG failed: " + ex.Message);
            }
            finally
            {
                RenderTexture.active = previousActiveRt;
                if (captured != null)
                {
                    UnityEngine.Object.Destroy(captured);
                }

                if (restoreWorldTk2d && worldTk2d != null)
                {
                    worldTk2d.CameraSettings.rect = previousWorldTk2dRect;
                }

                if (world != null)
                {
                    world.targetTexture = previousWorldTarget;
                    world.clearFlags = previousWorldClearFlags;
                    world.backgroundColor = previousWorldBackground;
                    world.rect = previousWorldRect;
                    world.cullingMask = previousWorldMask;
                }

                RestoreTemporarilyDisabledCameraEffects(disabledEffects);

                if (rt != null)
                {
                    RenderTexture.ReleaseTemporary(rt);
                }

                if (detachImageBuffer && detachedImageCamera != null && imageDrawBuffer != null)
                {
                    try { detachedImageCamera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, imageDrawBuffer); }
                    catch (Exception) { }
                }

                if (detachCompositionBuffer && detachedCompositionCamera != null && compositionBuffer != null)
                {
                    try { detachedCompositionCamera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, compositionBuffer); }
                    catch (Exception) { }
                }

                transparentPngCaptureInProgress = false;
            }
        }

        private static List<Behaviour> TemporarilyDisableTransparentUnsafeCameraEffects(Camera camera)
        {
            List<Behaviour> disabled = null;
            if (camera == null)
            {
                return null;
            }

            MonoBehaviour[] behaviours = camera.GetComponents<MonoBehaviour>();
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour == null || !behaviour.enabled)
                {
                    continue;
                }

                string typeName = behaviour.GetType().Name;
                if (TransparentCaptureSuppressedCameraEffects.Contains(typeName))
                {
                    if (disabled == null)
                    {
                        disabled = new List<Behaviour>();
                    }

                    behaviour.enabled = false;
                    disabled.Add(behaviour);
                }
            }

            return disabled;
        }

        private static void RestoreTemporarilyDisabledCameraEffects(List<Behaviour> disabled)
        {
            if (disabled == null)
            {
                return;
            }

            for (int i = 0; i < disabled.Count; i++)
            {
                if (disabled[i] != null)
                {
                    disabled[i].enabled = true;
                }
            }
        }

        private Camera GetGameplayHudCamera(Camera world)
        {
            GameCameras gameCameras = GameCameras.instance;
            if (gameCameras != null &&
                gameCameras.hudCamera != null &&
                gameCameras.hudCamera != world &&
                gameCameras.hudCamera.isActiveAndEnabled)
            {
                return gameCameras.hudCamera;
            }

            int hudMask = GetGameHudLayerMask();
            if (hudMask == 0)
            {
                return null;
            }

            Camera[] cameras = Camera.allCameras;
            for (int i = 0; i < cameras.Length; i++)
            {
                Camera candidate = cameras[i];
                if (candidate == null || candidate == world || !candidate.isActiveAndEnabled)
                {
                    continue;
                }

                int sourceMask = strippedMasks.ContainsKey(candidate) ? strippedMasks[candidate] : candidate.cullingMask;
                if ((sourceMask & hudMask) != 0)
                {
                    return candidate;
                }
            }

            return null;
        }

        private void RenderHudToTransparentTarget(Camera world, RenderTexture rt)
        {
            Camera hudCam = GetGameplayHudCamera(world);
            if (hudCam == null || rt == null)
            {
                return;
            }

            RenderTexture prevTarget = hudCam.targetTexture;
            CameraClearFlags prevClearFlags = hudCam.clearFlags;
            Rect prevRect = hudCam.rect;
            int prevMask = hudCam.cullingMask;
            tk2dCamera hudTk2d = hudCam.GetComponent<tk2dCamera>();
            bool restoreHudTk2d = hudTk2d != null && !hudTk2d.viewportClippingEnabled;
            Rect prevHudTk2dRect = restoreHudTk2d ? hudTk2d.CameraSettings.rect : default(Rect);

            try
            {
                int sourceMask = strippedMasks.ContainsKey(hudCam) ? strippedMasks[hudCam] : hudCam.cullingMask;
                int hudMask = GetGameHudLayerMask();
                if (hudMask == 0 || (sourceMask & hudMask) == 0)
                {
                    return;
                }

                hudCam.targetTexture = rt;
                hudCam.clearFlags = CameraClearFlags.Nothing;
                hudCam.rect = new Rect(0f, 0f, 1f, 1f);
                if (restoreHudTk2d)
                {
                    hudTk2d.CameraSettings.rect = new Rect(0f, 0f, 1f, 1f);
                }

                hudCam.cullingMask = sourceMask & hudMask;
                hudCam.Render();
            }
            finally
            {
                if (restoreHudTk2d && hudTk2d != null)
                {
                    hudTk2d.CameraSettings.rect = prevHudTk2dRect;
                }

                if (hudCam != null)
                {
                    hudCam.targetTexture = prevTarget;
                    hudCam.clearFlags = prevClearFlags;
                    hudCam.rect = prevRect;
                    hudCam.cullingMask = prevMask;
                }
            }
        }

        private void OpenTransparentExportDirectory()
        {
            try
            {
                string directory = EnsureExportDirectory();
                Process.Start(new ProcessStartInfo
                {
                    FileName = directory,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                SetTransparentPngMessage(UiText("Could not open export folder: ") + ex.Message);
                Log("ShaderStripMod open export folder failed: " + ex.Message);
            }
        }

        private void DrawTransparentPngSection(ref float y, float width)
        {
            UiSectionLabel(ref y, width, "Transparent PNG capture");
            DrawBackgroundSettingsLabel(ref y, width, "Renders the current view onto a clean transparent alpha background without menus or backdrops.");

            string captureLabel = HotkeyText("Capture transparent PNG{keySuffix}", HotkeyActions.CaptureTransparentPng);
            string openLabel = UiText("Open export folder");
            GUIStyle buttonStyle = backgroundSettingsButtonStyle ?? GUI.skin.button;
            bool captureClicked = false;
            bool openFolderClicked = false;
            if (width < 260f)
            {
                float captureHeight = Mathf.Max(28f, buttonStyle.CalcHeight(new GUIContent(captureLabel), width));
                captureClicked = UiButton(new Rect(0f, y, width, captureHeight), captureLabel, buttonStyle);
                y += captureHeight + 4f;
                float openHeight = Mathf.Max(28f, buttonStyle.CalcHeight(new GUIContent(openLabel), width));
                openFolderClicked = UiButton(new Rect(0f, y, width, openHeight), openLabel, buttonStyle);
                y += openHeight + 6f;
            }
            else
            {
                float openWidth = Mathf.Clamp(width * 0.36f, 120f, 185f);
                float captureWidth = Mathf.Max(1f, width - openWidth - 6f);
                float rowHeight = Mathf.Max(
                    28f,
                    buttonStyle.CalcHeight(new GUIContent(captureLabel), captureWidth),
                    buttonStyle.CalcHeight(new GUIContent(openLabel), openWidth));
                captureClicked = UiButton(new Rect(0f, y, captureWidth, rowHeight), captureLabel, buttonStyle);
                openFolderClicked = UiButton(new Rect(captureWidth + 6f, y, openWidth, rowHeight), openLabel, buttonStyle);
                y += rowHeight + 6f;
            }

            bool nextIncludeHud = DrawWrappedToggle(ref y, width, transparentPngIncludeHud, "Include Game HUD in transparent PNG (requires Game HUD toggle)");
            if (nextIncludeHud != transparentPngIncludeHud)
            {
                transparentPngIncludeHud = nextIncludeHud;
                SaveExportSettings();
            }

            if (transparentPngIncludeHud && !semanticCaptureFlags.ShowHud)
            {
                DrawBackgroundSettingsLabel(ref y, width, "Game HUD toggle is currently Off, so the HUD layer will be omitted.");
            }

            DrawBackgroundSettingsLabel(ref y, width, "Additive glow and particle shaders without alpha output may look faint on transparent backgrounds.");
            if (!string.IsNullOrEmpty(lastTransparentPngMessage))
            {
                DrawBackgroundSettingsLabel(ref y, width, lastTransparentPngMessage);
            }

            if (captureClicked)
            {
                RequestTransparentPngCapture();
            }

            if (openFolderClicked)
            {
                OpenTransparentExportDirectory();
            }
        }
    }
}
