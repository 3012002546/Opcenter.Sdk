using System.Collections.Concurrent;
using Opcenter.Sdk.SqlSugar.Mappings;

namespace Opcenter.Sdk.SqlSugar;

/// <summary>
/// Registers shared-table facet readers once at application startup.
/// </summary>
public static class OpcenterFacets
{
    private static readonly ConcurrentDictionary<(Type Facet, string EntityType), Func<FacetRow, Facet>> Readers = new();

    static OpcenterFacets()
    {
        StandardFacets.Register();
    }

    /// <summary>
    /// Registers a derived facet for its parent table and exact OP EntityType.
    /// The callback fills extension fields only and must not retain the row.
    /// </summary>
    public static void Register<TFacet>(string entityType, Action<TFacet, FacetRow> read)
        where TFacet : Facet, new()
    {
        ArgumentNullException.ThrowIfNull(read);
        if (string.IsNullOrWhiteSpace(entityType) || !entityType.Contains('.'))
        {
            throw new ArgumentException("Specify the full OP EntityType.", nameof(entityType));
        }

        var facetBase = typeof(TFacet).BaseType;
        while (facetBase is not null && !FacetTables.ByFacet.ContainsKey(facetBase))
        {
            facetBase = facetBase.BaseType;
        }

        if (facetBase is null)
        {
            throw new ArgumentException($"Derive {typeof(TFacet).Name} from a mapped parent-specific facet class.");
        }

        if (!Readers.TryAdd((facetBase, entityType), row =>
        {
            var result = new TFacet();
            read(result, row);
            return result;
        }))
        {
            throw new InvalidOperationException($"A reader for '{entityType}' is already registered for {facetBase.Name}.");
        }
    }

    internal static TFacet Read<TFacet>(string? entityType, FacetRow row) where TFacet : Facet, new()
    {
        return entityType is not null && Readers.TryGetValue((typeof(TFacet), entityType), out var create)
            ? (TFacet)create(row) : new TFacet();
    }
}
