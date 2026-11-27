namespace CommonBasicLibraries.AdvancedGeneralFunctionsAndProcesses.TextHandling;
public abstract class SingleFlatTextAction<T>(SingleFlatTextFormat<T> format) : ITextAction
    where T : class, IFlatMarker, new()
{
    public string Serialize(T item)
    {
        return format.Serialize(item);
    }

    protected abstract Task ExecuteAsync(T item);

    bool ITextAction.CanHandle(string text)
    {
        return format.CanHandle(text);
    }

    Task ITextAction.HandleAsync(string text)
    {
        T item = format.Deserialize(text);
        return ExecuteAsync(item);
    }
}