namespace Ujhhgtg.Library;

public class ChildOf<T>(T parent) where T : class
{
    public T Parent { get; private set; } = parent;
}
