using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShaderStripMod
{
    public sealed partial class ShaderStripMod
    {
        private sealed class BlurBehaviourOverride
        {
            internal Behaviour Target;
            internal bool OriginalEnabled;
        }

        private readonly RendererVisibilityOverride<Renderer> blurVignetteVisibility = new RendererVisibilityOverride<Renderer>();
        private readonly List<BlurBehaviourOverride> blurBehaviourOverrides = new List<BlurBehaviourOverride>();
        private readonly HashSet<Behaviour> blurTrackedBehaviours = new HashSet<Behaviour>();
        private readonly Dictionary<int, bool> semanticEnemyRendererCache = new Dictionary<int, bool>();
        private readonly Dictionary<int, bool> semanticNpcRendererCache = new Dictionary<int, bool>();
        private readonly Dictionary<int, bool> semanticTerrainRendererCache = new Dictionary<int, bool>();

        private static bool semanticTypesInitialized;
        private static Type healthManagerType;
        private static Type lookAnimNpcType;
        private static Type tk2dTileMapType;
        private static Type blurPlaneType;
        private static Type lightBlurredBackgroundType;

        private static void EnsureSemanticComponentTypes()
        {
            if (semanticTypesInitialized)
            {
                return;
            }

            semanticTypesInitialized = true;
            healthManagerType = Type.GetType("HealthManager, Assembly-CSharp", false);
            lookAnimNpcType = Type.GetType("LookAnimNPC, Assembly-CSharp", false);
            tk2dTileMapType = Type.GetType("tk2dTileMap, Assembly-CSharp", false);
            blurPlaneType = Type.GetType("BlurPlane, Assembly-CSharp", false);
            lightBlurredBackgroundType = Type.GetType("LightBlurredBackground, Assembly-CSharp", false);
        }

        private void ClearSemanticCaches()
        {
            semanticEnemyRendererCache.Clear();
            semanticNpcRendererCache.Clear();
            semanticTerrainRendererCache.Clear();
        }

        private void ApplySemanticCaptureFlags(SemanticCaptureFlags nextFlags)
        {
            if (semanticCaptureFlags.Equals(nextFlags))
            {
                return;
            }

            CapturePresetState nextState = CapturePresetPolicy.ApplySemanticFlagChange(captureMode, nextFlags);
            semanticCaptureFlags = nextFlags;
            captureMode = nextState.Mode;
            if (gameplayIsolationEnabled != nextState.IsolationEnabled)
            {
                SetGameplayIsolationEnabled(nextState.IsolationEnabled, nextState.Mode, false);
            }

            heroLayer = -1;
            visibleMask = 0;
            ClearSemanticCaches();
            SaveExportSettings();
            RefreshAfterPreserveManagerChange(false);
            Log("ShaderStripMod semantic toggles: enemies=" + semanticCaptureFlags.ShowEnemiesAndBosses +
                ", npcs=" + semanticCaptureFlags.ShowNpcs +
                ", terrain=" + semanticCaptureFlags.ShowTerrain +
                ", hud=" + semanticCaptureFlags.ShowHud +
                ", hideBlurVignette=" + semanticCaptureFlags.HideBlurAndVignette + ".");
        }

        private void ResetSemanticCaptureFlags()
        {
            SemanticCaptureFlags cleared = default(SemanticCaptureFlags);
            if (!semanticCaptureFlags.HasAnyActive)
            {
                return;
            }

            semanticCaptureFlags = cleared;
            heroLayer = -1;
            visibleMask = 0;
            ClearSemanticCaches();
            SaveExportSettings();
            RefreshAfterPreserveManagerChange(false);
            Log("ShaderStripMod semantic toggles cleared.");
        }

        private static bool HasComponentInParent(Transform transform, Type type)
        {
            if (transform == null || type == null)
            {
                return false;
            }

            try
            {
                return transform.GetComponentInParent(type) != null;
            }
            catch
            {
                return false;
            }
        }

        private bool IsSemanticVisibleLayerRenderer(Renderer renderer)
        {
            if (renderer == null || renderer.gameObject == null)
            {
                return false;
            }

            string layerName = LayerMask.LayerToName(renderer.gameObject.layer);
            if (semanticCaptureFlags.ShowEnemiesAndBosses &&
                (string.Equals(layerName, "Enemies", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(layerName, "Enemy Attack", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(layerName, "Corpse", StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            if (semanticCaptureFlags.ShowTerrain &&
                (string.Equals(layerName, "Terrain", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(layerName, "Soft Terrain", StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            return false;
        }

        private bool IsBlurOrVignetteSuppressedRenderer(Renderer renderer)
        {
            if (!semanticCaptureFlags.HideBlurAndVignette || renderer == null || renderer.gameObject == null)
            {
                return false;
            }

            if (blurVignetteVisibility.Contains(renderer))
            {
                return true;
            }

            EnsureSemanticComponentTypes();
            if (HasComponentInParent(renderer.transform, blurPlaneType))
            {
                return true;
            }

            HeroController hero = HeroController.SilentInstance;
            if (hero != null)
            {
                if (hero.heroLight != null && renderer == hero.heroLight)
                {
                    return true;
                }

                if (hero.vignette != null &&
                    (renderer == hero.vignette || renderer.transform.IsChildOf(hero.vignette.transform)))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsNpcPathMatch(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return false;
            }

            if (path.StartsWith("_NPCs/", StringComparison.OrdinalIgnoreCase))
            {
                return !path.EndsWith("/Prompt Marker", StringComparison.OrdinalIgnoreCase) &&
                    path.IndexOf("Dream Dialogue", StringComparison.OrdinalIgnoreCase) < 0;
            }

            if (!ContainsAny(path, NpcNameHints))
            {
                return false;
            }

            if (path.IndexOf("particle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                path.IndexOf("hut_lit", StringComparison.OrdinalIgnoreCase) >= 0 ||
                path.IndexOf("Prompt Marker", StringComparison.OrdinalIgnoreCase) >= 0 ||
                path.IndexOf("Dream Dialogue", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            string root = GetFirstPathSegment(path);
            return !string.Equals(root, "_Scenery", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(root, "Game_Map", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(root, "_GameCameras", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(root, "_GameManager", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(root, "_Areas", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsSemanticPreservedRenderer(Renderer renderer)
        {
            if (!semanticCaptureFlags.HasSceneRendererTargets ||
                renderer == null ||
                renderer.gameObject == null ||
                IsProxyRenderer(renderer) ||
                IsBlurOrVignetteSuppressedRenderer(renderer))
            {
                return false;
            }

            string path = CleanUnityPath(GetObjectPath(renderer.gameObject));
            if (IsHeroEntityPath(path))
            {
                return false;
            }

            if (IsSemanticVisibleLayerRenderer(renderer))
            {
                return true;
            }

            EnsureSemanticComponentTypes();
            int id = renderer.GetInstanceID();

            if (semanticCaptureFlags.ShowEnemiesAndBosses)
            {
                bool matchedEnemy;
                if (!semanticEnemyRendererCache.TryGetValue(id, out matchedEnemy))
                {
                    matchedEnemy = HasComponentInParent(renderer.transform, healthManagerType) ||
                        (!string.IsNullOrEmpty(path) &&
                            path.StartsWith("Battle Scene/", StringComparison.OrdinalIgnoreCase) &&
                            !IsIgnoredEntityPath(path));
                    semanticEnemyRendererCache[id] = matchedEnemy;
                }

                if (matchedEnemy)
                {
                    return true;
                }
            }

            if (semanticCaptureFlags.ShowNpcs)
            {
                bool matchedNpc;
                if (!semanticNpcRendererCache.TryGetValue(id, out matchedNpc))
                {
                    matchedNpc = IsNpcPathMatch(path) ||
                        HasComponentInParent(renderer.transform, lookAnimNpcType);
                    semanticNpcRendererCache[id] = matchedNpc;
                }

                if (matchedNpc)
                {
                    return true;
                }
            }

            if (semanticCaptureFlags.ShowTerrain)
            {
                bool matchedTerrain;
                if (!semanticTerrainRendererCache.TryGetValue(id, out matchedTerrain))
                {
                    matchedTerrain = HasComponentInParent(renderer.transform, tk2dTileMapType);
                    semanticTerrainRendererCache[id] = matchedTerrain;
                }

                if (matchedTerrain)
                {
                    return true;
                }
            }

            return false;
        }

        private void ApplyBlurAndVignetteSuppression()
        {
            if (!gameplayIsolationEnabled || !semanticCaptureFlags.HideBlurAndVignette || IsMenuScene(GetActiveSceneName()))
            {
                ReleaseBlurAndVignetteSuppression();
                return;
            }

            EnsureSemanticComponentTypes();
            HeroController hero = HeroController.SilentInstance;
            if (hero != null)
            {
                if (hero.heroLight != null)
                {
                    blurVignetteVisibility.Hold(hero.heroLight, r => r.forceRenderingOff, (r, value) => r.forceRenderingOff = value);
                }

                if (hero.vignette != null)
                {
                    Renderer[] vignetteRenderers = hero.vignette.GetComponentsInChildren<Renderer>(true);
                    for (int i = 0; i < vignetteRenderers.Length; i++)
                    {
                        if (vignetteRenderers[i] != null)
                        {
                            blurVignetteVisibility.Hold(vignetteRenderers[i], r => r.forceRenderingOff, (r, value) => r.forceRenderingOff = value);
                        }
                    }
                }
            }

            if (blurPlaneType != null)
            {
                UnityEngine.Object[] planes = Resources.FindObjectsOfTypeAll(blurPlaneType);
                for (int i = 0; i < planes.Length; i++)
                {
                    Component component = planes[i] as Component;
                    if (component == null || component.gameObject == null || !component.gameObject.activeInHierarchy)
                    {
                        continue;
                    }

                    Renderer[] renderers = component.GetComponentsInChildren<Renderer>(true);
                    for (int j = 0; j < renderers.Length; j++)
                    {
                        if (renderers[j] != null)
                        {
                            blurVignetteVisibility.Hold(renderers[j], r => r.forceRenderingOff, (r, value) => r.forceRenderingOff = value);
                        }
                    }
                }
            }

            if (lightBlurredBackgroundType != null)
            {
                UnityEngine.Object[] lightBlurs = Resources.FindObjectsOfTypeAll(lightBlurredBackgroundType);
                for (int i = 0; i < lightBlurs.Length; i++)
                {
                    Behaviour behaviour = lightBlurs[i] as Behaviour;
                    if (behaviour == null || behaviour.gameObject == null || !behaviour.gameObject.activeInHierarchy)
                    {
                        continue;
                    }

                    if (!blurTrackedBehaviours.Contains(behaviour))
                    {
                        blurTrackedBehaviours.Add(behaviour);
                        blurBehaviourOverrides.Add(new BlurBehaviourOverride
                        {
                            Target = behaviour,
                            OriginalEnabled = behaviour.enabled
                        });
                    }

                    if (behaviour.enabled)
                    {
                        behaviour.enabled = false;
                    }
                }
            }
        }

        private void ReassertBlurVignetteSuppression()
        {
            if (!gameplayIsolationEnabled || !semanticCaptureFlags.HideBlurAndVignette)
            {
                return;
            }

            blurVignetteVisibility.Reassert(r => r != null, (r, value) => r.forceRenderingOff = value);
            for (int i = 0; i < blurBehaviourOverrides.Count; i++)
            {
                Behaviour target = blurBehaviourOverrides[i].Target;
                if (target != null && target.enabled)
                {
                    target.enabled = false;
                }
            }
        }

        private void ReleaseBlurAndVignetteSuppression()
        {
            blurVignetteVisibility.ReleaseAll(r => r != null, (r, value) => r.forceRenderingOff = value);
            for (int i = 0; i < blurBehaviourOverrides.Count; i++)
            {
                BlurBehaviourOverride entry = blurBehaviourOverrides[i];
                if (entry.Target != null)
                {
                    entry.Target.enabled = entry.OriginalEnabled;
                }
            }

            blurBehaviourOverrides.Clear();
            blurTrackedBehaviours.Clear();
        }
    }
}
