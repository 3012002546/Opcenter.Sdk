using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

/// <summary>
/// Registers the flattened value object columns after SqlSugar 5.1.4.167 builds entity metadata.
/// </summary>
internal sealed class OwnedEntityMetadataCache : ICacheService
{
    private const string EntityPrefix = "Opcenter.Sdk.SqlSugar:";

    private readonly ICacheService _cache;

    internal OwnedEntityMetadataCache(ICacheService cache)
    {
        _cache = cache;
    }

    public V GetOrCreate<V>(string key, Func<V> create, int cacheDurationInSeconds)
    {
        if (typeof(V) != typeof(EntityInfo))
        {
            return _cache.GetOrCreate(key, create, cacheDurationInSeconds);
        }

        return _cache.GetOrCreate(EntityPrefix + key, () =>
        {
            var value = create();
            if (value is EntityInfo entity)
            {
                OpcenterEntityMappings.ConfigureOwnedColumns(entity);
            }

            return value;
        }, cacheDurationInSeconds);
    }

    public void Add<V>(string key, V value) => _cache.Add(GetKey<V>(key), value);

    public void Add<V>(string key, V value, int cacheDurationInSeconds) =>
        _cache.Add(GetKey<V>(key), value, cacheDurationInSeconds);

    public bool ContainsKey<V>(string key) => _cache.ContainsKey<V>(GetKey<V>(key));

    public V Get<V>(string key) => _cache.Get<V>(GetKey<V>(key));

    public void Remove<V>(string key) => _cache.Remove<V>(GetKey<V>(key));

    public IEnumerable<string> GetAllKey<V>()
    {
        var keys = _cache.GetAllKey<V>();
        return typeof(V) == typeof(EntityInfo)
            ? keys.Where(key => key.StartsWith(EntityPrefix, StringComparison.Ordinal)).Select(key => key[EntityPrefix.Length..])
            : keys;
    }

    private static string GetKey<V>(string key)
    {
        return typeof(V) == typeof(EntityInfo) ? EntityPrefix + key : key;
    }
}
