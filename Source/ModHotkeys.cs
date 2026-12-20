namespace ShaderStripMod
{
    internal enum ModHotkeyAction
    {
        None,
        CloseBrowser,
        ToggleBrowser,
        ToggleCameraPin,
        DumpLoadedAssets,
        ReloadPreserveList,
        ToggleGameplayIsolation,
        CaptureTransparentPng
    }

    internal static class ModHotkeyPolicy
    {
        internal static ModHotkeyAction Resolve(
            bool browserVisible,
            bool escapePressed,
            bool browserTogglePressed,
            bool cameraPinPressed,
            bool dumpPressed,
            bool reloadPressed,
            bool isolationPressed)
        {
            return Resolve(
                browserVisible,
                escapePressed,
                browserTogglePressed,
                cameraPinPressed,
                dumpPressed,
                reloadPressed,
                isolationPressed,
                false,
                false);
        }

        internal static ModHotkeyAction Resolve(
            bool browserVisible,
            bool escapePressed,
            bool browserTogglePressed,
            bool cameraPinPressed,
            bool dumpPressed,
            bool reloadPressed,
            bool isolationPressed,
            bool textInputBlocksToggle)
        {
            return Resolve(
                browserVisible,
                escapePressed,
                browserTogglePressed,
                cameraPinPressed,
                dumpPressed,
                reloadPressed,
                isolationPressed,
                textInputBlocksToggle,
                false);
        }

        internal static ModHotkeyAction Resolve(
            bool browserVisible,
            bool escapePressed,
            bool browserTogglePressed,
            bool cameraPinPressed,
            bool dumpPressed,
            bool reloadPressed,
            bool isolationPressed,
            bool textInputBlocksToggle,
            bool captureTransparentPngPressed)
        {
            if (browserVisible && escapePressed)
            {
                return ModHotkeyAction.CloseBrowser;
            }

            if (browserTogglePressed && !(browserVisible && textInputBlocksToggle))
            {
                return ModHotkeyAction.ToggleBrowser;
            }

            // The browser owns keyboard input while open, including text fields.
            if (browserVisible)
            {
                return ModHotkeyAction.None;
            }

            if (cameraPinPressed)
            {
                return ModHotkeyAction.ToggleCameraPin;
            }

            if (dumpPressed)
            {
                return ModHotkeyAction.DumpLoadedAssets;
            }

            if (reloadPressed)
            {
                return ModHotkeyAction.ReloadPreserveList;
            }

            if (isolationPressed)
            {
                return ModHotkeyAction.ToggleGameplayIsolation;
            }

            if (captureTransparentPngPressed)
            {
                return ModHotkeyAction.CaptureTransparentPng;
            }

            return ModHotkeyAction.None;
        }
    }
}
