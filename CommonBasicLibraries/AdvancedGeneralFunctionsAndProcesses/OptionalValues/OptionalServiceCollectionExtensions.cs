using Microsoft.Extensions.DependencyInjection;

namespace CommonBasicLibraries.AdvancedGeneralFunctionsAndProcesses.OptionalValues;
public static class OptionalServiceCollectionExtensions
{
    public static IServiceCollection AddOptional<TService>(this IServiceCollection services)
        where TService : class
    {
        return services.AddTransient(typeof(Optional<TService>), provider =>
        {
            TService? service = provider.GetService<TService>();
            Optional<TService> optional = service is null
                ? new None()
                : new Some<TService>(service);
            return optional;
        });
    }
}