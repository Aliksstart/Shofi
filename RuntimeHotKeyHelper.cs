using System.Runtime.InteropServices;

namespace Shofi
{
    public static class RuntimeHotKeyHelper
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(
            IntPtr hWnd, int id, HotKeyModifiers modifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(
            IntPtr hWnd, int id);

        public static bool TryRegister(
            IntPtr hWnd,
            int id,
            HotKeyModifiers modifiers,
            Keys key,
            out int errorCode)
        {
            bool success = RegisterHotKey(hWnd, id, modifiers, (uint)key);
            errorCode = success ? 0 : Marshal.GetLastWin32Error();
            return success;
        }

        public static bool TryUnregister(
            IntPtr hWnd,
            int id,
            out int errorCode)
        {
            bool success = UnregisterHotKey(hWnd, id);
            errorCode = success ? 0 : Marshal.GetLastWin32Error();
            return success;
        }
    }
}
