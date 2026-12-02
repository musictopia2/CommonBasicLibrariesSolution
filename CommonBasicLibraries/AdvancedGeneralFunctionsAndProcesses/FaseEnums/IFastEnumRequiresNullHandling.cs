namespace CommonBasicLibraries.AdvancedGeneralFunctionsAndProcesses.FaseEnums;
/// <summary>
/// Opts a fast enum into checking for empty values in switch expressions.
/// Failed lookups can still return an empty value without this interface.
/// </summary>
public interface IFastEnumRequiresNullHandling { }