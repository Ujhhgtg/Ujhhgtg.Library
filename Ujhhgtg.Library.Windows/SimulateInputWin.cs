using Vanara.PInvoke;

namespace Ujhhgtg.Library.Windows;

public static class SimulateInputWin
{
    public static uint SendInput(List<User32.INPUT> inputs, int size)
    {
        return User32.SendInput(Convert.ToUInt32(inputs.Count), [.. inputs], size);
    }
}
