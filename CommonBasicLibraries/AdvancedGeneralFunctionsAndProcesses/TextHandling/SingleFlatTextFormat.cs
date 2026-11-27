namespace CommonBasicLibraries.AdvancedGeneralFunctionsAndProcesses.TextHandling;
public class SingleFlatTextFormat<T>
    where T : class, IFlatMarker, new()
{
    private const string _delimiter = "\t";
    private readonly string _prefix;

    public SingleFlatTextFormat(string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix) || prefix.Contains('|'))
        {
            throw new CustomBasicException(
                "An action prefix must be nonempty and cannot contain '|'.");
        }

        _prefix = prefix + "|";
    }

    public string Serialize(T item)
    {
        ArgumentNullException.ThrowIfNull(item);

        BasicList<T> entries = [item];

        return _prefix + entries.SerializeText(_delimiter);
    }

    public bool CanHandle(string text)
    {
        return text.StartsWith(_prefix, StringComparison.Ordinal);
    }

    public T Deserialize(string text)
    {
        if (!CanHandle(text))
        {
            throw new CustomBasicException(
                "The contents do not have the expected action prefix.");
        }

        string contents = text[_prefix.Length..];

        BasicList<T> entries =
            contents.DeserializeDelimitedTextList<T>(_delimiter);

        if (entries.Count != 1)
        {
            throw new CustomBasicException(
                "Expected exactly one entry for this text format.");
        }

        return entries[0];
    }
}