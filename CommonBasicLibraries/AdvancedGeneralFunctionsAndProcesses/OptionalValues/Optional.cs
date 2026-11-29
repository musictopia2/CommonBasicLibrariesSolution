namespace CommonBasicLibraries.AdvancedGeneralFunctionsAndProcesses.OptionalValues;
public union Optional<T>(Some<T>, None)
{
    public bool HasValue => Value is Some<T>;

    public T GetValue() =>
        Value is Some<T> present
            ? present.Item
            : throw new InvalidOperationException(
                "This optional has no value. Check HasValue before calling GetValue().");
}