using UnityEngine;

namespace ShaderStripMod
{
    public sealed partial class ShaderStripMod
    {
        private const int TextureBrowserHotkeysTab = 9;
        private float hotkeysContentHeight = 680f;

        private void DrawHotkeysTab(Rect content)
        {
            RefreshModdingApiConsoleHotkey();
            if (backgroundSettingsLabelStyle == null) backgroundSettingsLabelStyle = new GUIStyle(GUI.skin.label) { wordWrap = true };
            UiBox(content, "");
            Rect viewport = new Rect(content.x + 10f, content.y + 10f, content.width - 20f, content.height - 20f);
            float width = Mathf.Max(100f, viewport.width - 20f);
            bool cancelCapture = false;

            if (IsHotkeyCaptureActive())
            {
                float bannerY = viewport.y;
                float bannerWidth = viewport.width;
                string prompt = UiText("Press a key for") + " \"" + UiText(HotkeyActions.GetDisplayName(hotkeyCaptureActionId)) + "\" " + UiText("or Esc to cancel.");
                float promptHeight = backgroundSettingsLabelStyle.CalcHeight(new GUIContent(prompt), bannerWidth);
                Color previousColor = GUI.color;
                try
                {
                    GUI.color = new Color(1f, .9f, .35f, 1f);
                    UiLabel(new Rect(viewport.x, bannerY, bannerWidth, promptHeight), prompt, backgroundSettingsLabelStyle);
                }
                finally
                {
                    GUI.color = previousColor;
                }

                bannerY += promptHeight + 6f;
                if (UiButton(new Rect(viewport.x, bannerY, Mathf.Min(200f, bannerWidth), 28f), "Cancel capture"))
                {
                    cancelCapture = true;
                }

                bannerY += 36f;
                float consumed = bannerY - viewport.y;
                viewport.y = bannerY;
                viewport.height = Mathf.Max(40f, viewport.height - consumed);
            }

            Rect view = new Rect(0, 0, width, Mathf.Max(viewport.height, hotkeysContentHeight));
            textureBrowserDetailScroll = GUI.BeginScrollView(viewport, textureBrowserDetailScroll, view);
            float y = 0f;
            DrawHotkeysLabel(ref y, width, "Changes save immediately to ShaderStripMod.hotkeys.txt. Esc, Enter, Tab and arrows are reserved.");
            DrawHotkeysLabel(ref y, width, "Conflicts are checked between mod actions and Modding API Console. Hollow Knight and other mods may still use the same key.");
            UiSectionLabel(ref y, width, "Hotkey actions");

            string changeRequest = null;
            string clearRequest = null;
            string resetRequest = null;
            bool resetAll = false;

            bool captureActive = IsHotkeyCaptureActive();
            for (int i = 0; i < HotkeyActions.All.Length; i++)
            {
                string action = HotkeyActions.All[i];
                string key = HotkeyLabel(action);
                string line = UiText(HotkeyActions.GetDisplayName(action)) + " - " + (key.Length == 0 ? UiText("Not set") : key);
                DrawHotkeysLabel(ref y, width, line);
                string externalConflict = GetExternalHotkeyConflictWarning(action);
                if (!string.IsNullOrEmpty(externalConflict))
                {
                    Color previousColor = GUI.color;
                    try
                    {
                        GUI.color = new Color(1f, .9f, .35f, 1f);
                        DrawHotkeysLabel(ref y, width, externalConflict);
                    }
                    finally
                    {
                        GUI.color = previousColor;
                    }
                }
                float buttonWidth = Mathf.Max(70f, (width - 12f) / 3f);
                bool previousEnabled = GUI.enabled;
                GUI.enabled = previousEnabled && !captureActive;
                if (UiButton(new Rect(0, y, buttonWidth, 28f), "Change")) changeRequest = action;
                if (UiButton(new Rect(buttonWidth + 6f, y, buttonWidth, 28f), "Clear key")) clearRequest = action;
                if (UiButton(new Rect((buttonWidth + 6f) * 2f, y, buttonWidth, 28f), "Reset default")) resetRequest = action;
                GUI.enabled = previousEnabled;
                y += 34f;
            }

            y += 4f;
            bool previousEnabledAll = GUI.enabled;
            GUI.enabled = previousEnabledAll && !captureActive;
            if (UiButton(new Rect(0, y, Mathf.Min(220f, width), 30f), "Reset all defaults"))
            {
                resetAll = true;
            }

            GUI.enabled = previousEnabledAll;
            y += 40f;
            if (!string.IsNullOrEmpty(hotkeyProfileMessage))
            {
                DrawHotkeysLabel(ref y, width, hotkeyProfileMessage);
            }

            GUI.EndScrollView();
            hotkeysContentHeight = Mathf.Max(620f, y + 16f);

            if (cancelCapture) CancelHotkeyCapture();
            if (changeRequest != null) BeginHotkeyCapture(changeRequest);
            if (clearRequest != null) ClearHotkey(clearRequest);
            if (resetRequest != null) ResetHotkey(resetRequest);
            if (resetAll) ResetAllHotkeys();
        }

        private void DrawHotkeysLabel(ref float y, float width, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            text = UiText(text);
            float height = backgroundSettingsLabelStyle.CalcHeight(new GUIContent(text), width);
            UiLabel(new Rect(0, y, width, height), text, backgroundSettingsLabelStyle);
            y += height + 8f;
        }
    }
}
