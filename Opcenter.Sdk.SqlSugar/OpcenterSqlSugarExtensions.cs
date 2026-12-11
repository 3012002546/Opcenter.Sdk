using Opcenter.Sdk.SqlSugar.Mappings;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar;

/// <summary>
/// Registers the Opcenter SQL Server mappings with SqlSugar.
/// </summary>
public static class OpcenterSqlSugarExtensions
{
    /// <summary>
    /// Adds the Opcenter mappings before the SqlSugar client is created.
    /// </summary>
    /// <param name="services">
    /// The external services configuration for the SQL Server connection.
    /// </param>
    /// <returns>
    /// The same external services configuration.
    /// </returns>
    public static ConfigureExternalServices AddOpcenterMappings(this ConfigureExternalServices services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.EntityNameService -= OpcenterEntityMappings.ConfigureTable;
        services.EntityNameService += OpcenterEntityMappings.ConfigureTable;
        services.EntityService -= OpcenterEntityMappings.ConfigureColumn;
        services.EntityService += OpcenterEntityMappings.ConfigureColumn;

        if (services.ReflectionInoCacheService is not OwnedEntityMetadataCache)
        {
            services.ReflectionInoCacheService = new OwnedEntityMetadataCache(services.ReflectionInoCacheService);
        }

        NavigationProjection.RegisterQueryableHook();
        return services;
    }
}
