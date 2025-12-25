namespace Ujhhgtg.Library.ExtensionMethods;

public static class AsyncExtensionMethods
{
    public static void RunSync(this Task task)
    {
        task.GetAwaiter().GetResult();
    }

    public static T RunSync<T>(this Task<T> task)
    {
        task.GetAwaiter().GetResult();
        return task.Result;
    }
}
