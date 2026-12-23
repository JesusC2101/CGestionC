using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace GestionContrasenas.Helpers
{
    /// <summary>
    /// Aplica el color de barra de título de Windows (DWM) según el tema activo.
    /// Funciona en Windows 11 y Windows 10 build 19041+.
    /// </summary>
    public static class TitleBarHelper
    {
        // DWMWA_CAPTION_COLOR  = 35  (Windows 11 21H2+)
        // DWMWA_USE_IMMERSIVE_DARK_MODE = 20
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_CAPTION_COLOR           = 35;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd, int attr, ref int pvAttr, int cbAttr);

        /// <summary>
        /// Llama a esto después de que la ventana tenga handle (en Loaded o SourceInitialized).
        /// isDark = true → barra oscura; false → barra clara.
        /// </summary>
        public static void Apply(Window window, bool isDark)
        {
            var hwnd = new WindowInteropHelper(window).Handle;
            if (hwnd == IntPtr.Zero) return;

            // Modo oscuro/claro (Windows 10 / 11)
            int darkMode = isDark ? 1 : 0;
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE,
                                  ref darkMode, sizeof(int));

            // Color exacto de la barra (Windows 11 21H2+, ignorado silenciosamente en W10)
            // COLORREF es 0x00BBGGRR
            int color = isDark
                ? ToBgr(0x0F, 0x17, 0x2A)   // #0F172A  (fondo oscuro)
                : ToBgr(0x63, 0x66, 0xF1);   // #6366F1  (indigo — igual que el header)
            DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR,
                                  ref color, sizeof(int));
        }

        private static int ToBgr(byte r, byte g, byte b)
            => b << 16 | g << 8 | r;
    }
}
