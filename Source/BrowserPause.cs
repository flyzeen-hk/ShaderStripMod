using System;
using System.Reflection;
using UnityEngine;
namespace ShaderStripMod
{
    internal static class BrowserPausePolicy
    {
        private static bool gamePauseLookupInitialized;
        private static PropertyInfo gameManagerUnsafeInstanceProperty;
        private static PropertyInfo gameManagerInstanceProperty;
        private static MethodInfo isGamePausedMethod;

        internal static float ResolveRestoreTimeScale(
            float previousTimeScale,
            bool previousAudioPause,
            bool hasExternalGamePause,
            bool externalGamePaused)
        {
            if (float.IsNaN(previousTimeScale) || float.IsInfinity(previousTimeScale) || previousTimeScale < 0f)
            {
                return 1f;
            }

            // A temporary hitstop (e.g. FreezeMoment) can leave Time.timeScale == 0 while the game is not paused.
            if (previousTimeScale <= 0f && hasExternalGamePause && !externalGamePaused && !previousAudioPause)
            {
                return 1f;
            }

            return previousTimeScale;
        }

        internal static bool TryGetExternalGamePauseState(out bool isGamePaused)
        {
            isGamePaused = false;
            try
            {
                if (!gamePauseLookupInitialized)
                {
                    gamePauseLookupInitialized = true;
                    Type gameManagerType = Type.GetType("GameManager, Assembly-CSharp", false);
                    if (gameManagerType != null)
                    {
                        gameManagerUnsafeInstanceProperty = gameManagerType.GetProperty("UnsafeInstance", BindingFlags.Public | BindingFlags.Static);
                        gameManagerInstanceProperty = gameManagerType.GetProperty("instance", BindingFlags.Public | BindingFlags.Static);
                        isGamePausedMethod = gameManagerType.GetMethod("IsGamePaused", BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
                    }
                }

                PropertyInfo instanceProperty = gameManagerUnsafeInstanceProperty ?? gameManagerInstanceProperty;
                if (instanceProperty == null || isGamePausedMethod == null)
                {
                    return false;
                }

                object instance = instanceProperty.GetValue(null, null);
                if (instance == null || instance.Equals(null))
                {
                    return false;
                }

                object paused = isGamePausedMethod.Invoke(instance, null);
                if (paused is bool)
                {
                    isGamePaused = (bool)paused;
                    return true;
                }
            }
            catch
            {
            }

            return false;
        }
    }

    public sealed partial class ShaderStripMod
    {
        private bool browserPreviousAudioPause;

        private void UpdateTextureBrowserPause()
        {
            if (textureBrowserVisible && pauseGameWhileBrowserOpen)
            {
                if (!textureBrowserPauseActive)
                {
                    float currentScale = Time.timeScale;
                    textureBrowserPreviousTimeScale = float.IsNaN(currentScale) || float.IsInfinity(currentScale) || currentScale < 0f ? 1f : currentScale;
                    browserPreviousAudioPause = AudioListener.pause;
                    textureBrowserPauseActive = true;
                }
                // Game code may reset its time scale; also suspend audio to prevent stuck loops.
                Time.timeScale = 0f;
                AudioListener.pause = true;
            }
            else ReleaseTextureBrowserPause();
        }

        private void ReleaseTextureBrowserPause()
        {
            if (!textureBrowserPauseActive) return;
            bool externalGamePaused;
            bool hasExternalGamePause = BrowserPausePolicy.TryGetExternalGamePauseState(out externalGamePaused);
            Time.timeScale = BrowserPausePolicy.ResolveRestoreTimeScale(
                textureBrowserPreviousTimeScale,
                browserPreviousAudioPause,
                hasExternalGamePause,
                externalGamePaused);
            AudioListener.pause = browserPreviousAudioPause;
            textureBrowserPreviousTimeScale = 1f;
            textureBrowserPauseActive = false;
        }
    }
}

