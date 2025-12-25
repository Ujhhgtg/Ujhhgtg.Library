using Vanara.PInvoke;

namespace Ujhhgtg.Library.Windows;

public class HotKeyWin(HWND handle, int id, User32.HotKeyModifiers modifiers, Keys key)
{
    public bool Register() => User32.RegisterHotKey(handle, id, modifiers, (uint)key);

    public bool Unregister() => User32.UnregisterHotKey(handle, id);
}