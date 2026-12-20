using System;

namespace ShaderStripMod
{
    internal enum RenderSceneState
    {
        Menu,
        GameplayWithHero,
        GameplayWithoutHero
    }

    internal static class RenderStatePolicy
    {
        internal static RenderSceneState Classify(bool menuScene, bool heroPresent)
        {
            if (menuScene)
            {
                return RenderSceneState.Menu;
            }

            return heroPresent ? RenderSceneState.GameplayWithHero : RenderSceneState.GameplayWithoutHero;
        }
    }

    internal static class GameplayScenePolicy
    {
        private static readonly string[] GlobalPoolPrefixes =
        {
            "_GameManager/GlobalPool/",
            "GlobalPool/",
            "Global Pool/"
        };

        private static readonly string[] GlobalPoolRoots =
        {
            "_GameManager/GlobalPool",
            "GlobalPool",
            "Global Pool"
        };

        internal static bool IsDontDestroyOnLoadScene(string sceneName)
        {
            return string.Equals(sceneName, "DontDestroyOnLoad", StringComparison.OrdinalIgnoreCase);
        }

        internal static bool IsPooledDontDestroyOnLoadPath(string objectPath)
        {
            if (string.IsNullOrEmpty(objectPath))
            {
                return false;
            }

            for (int i = 0; i < GlobalPoolPrefixes.Length; i++)
            {
                if (objectPath.StartsWith(GlobalPoolPrefixes[i], StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        internal static bool IsPooledDontDestroyOnLoadTargetPath(string objectPath)
        {
            if (string.IsNullOrEmpty(objectPath))
            {
                return false;
            }

            if (IsPooledDontDestroyOnLoadPath(objectPath))
            {
                return true;
            }

            for (int i = 0; i < GlobalPoolRoots.Length; i++)
            {
                if (string.Equals(objectPath, GlobalPoolRoots[i], StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
