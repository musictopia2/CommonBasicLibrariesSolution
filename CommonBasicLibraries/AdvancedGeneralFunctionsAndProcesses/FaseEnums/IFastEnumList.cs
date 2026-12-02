namespace CommonBasicLibraries.AdvancedGeneralFunctionsAndProcesses.FaseEnums;
public interface IFastEnumList<A> : IFastEnumSimple
    where A : struct, IFastEnumList<A>
{
    BasicList<A> CompleteList { get; }
}