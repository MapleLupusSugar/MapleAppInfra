using MapleAppInfra.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace MapleAppInfra.Extentions;

/// <summary>
/// DI用拡張メソッドクラス
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMapleLogger(
        this IServiceCollection services,
        IReadOnlyDictionary<int, LogDefinition> definitions)
    {
        services.AddSingleton(definitions);
        services.AddSingleton(typeof(IMapleLogger<>), typeof(MapleLogger<>));

        return services;
    }
}