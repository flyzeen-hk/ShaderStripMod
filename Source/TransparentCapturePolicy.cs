using System;
using System.Text;

namespace ShaderStripMod
{
    internal static class TransparentCapturePolicy
    {
        internal const int MinDimension = 1;
        internal const int MaxDimension = 8192;

        internal static int ClampDimension(int value)
        {
            if (value < MinDimension)
            {
                return MinDimension;
            }

            if (value > MaxDimension)
            {
                return MaxDimension;
            }

            return value;
        }

        internal static bool ResolveIncludeHud(bool showHudEnabled, bool includeHudOption)
        {
            return showHudEnabled && includeHudOption;
        }

        internal static string SanitizeSceneSegment(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                return "scene";
            }

            StringBuilder sb = new StringBuilder(sceneName.Length);
            for (int i = 0; i < sceneName.Length; i++)
            {
                char ch = sceneName[i];
                if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9') || ch == '_' || ch == '-')
                {
                    sb.Append(ch);
                }
                else
                {
                    sb.Append('_');
                }
            }

            string trimmed = sb.ToString().Trim('_');
            return trimmed.Length > 0 ? trimmed : "scene";
        }

        internal static string BuildFileName(string sceneName, DateTime timestamp)
        {
            return "capture_transparent_" + SanitizeSceneSegment(sceneName) + "_" + timestamp.ToString("yyyyMMdd_HHmmss") + ".png";
        }
    }
}
