using Vanara.PInvoke;
using static Vanara.PInvoke.User32;

namespace Ujhhgtg.Library.Windows;

public class WindowUtilsWin
{
    public static HWND Get(string? className, string? windowName) => FindWindow(className, windowName);

    public static bool Move(HWND handle, int left, int top, int width, int height) => MoveWindow(handle, left, top, width, height, true);

    public static void EnableChrome(HWND handle)
    {
        var style = GetWindowLongPtr(handle, WindowLongFlags.GWL_STYLE).ToInt64();
        style &= ~(long)WindowStyles.WS_POPUP;
        style |= (long)WindowStyles.WS_CAPTION;
        style |= (long)WindowStyles.WS_OVERLAPPEDWINDOW;
        SetWindowLong(handle, WindowLongFlags.GWL_STYLE, new nint(style));
        SetWindowPos(handle, nint.Zero, 0, 0, 0, 0,
        SetWindowPosFlags.SWP_NOMOVE |
              SetWindowPosFlags.SWP_NOSIZE |
              SetWindowPosFlags.SWP_NOZORDER |
              SetWindowPosFlags.SWP_FRAMECHANGED);
    }

    public static RECT GetDimensions(nint handle)
    {
        GetWindowRect(handle, out var rect);
        return rect;
    }
}
