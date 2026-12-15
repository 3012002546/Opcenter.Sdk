using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

// Facets are response-only. The ordinary entity contract keeps [JsonIgnore] for commands and serialization.
internal sealed class ODataFacetConverter<TEntity> : JsonConverter<TEntity>
{
    private readonly PropertyInfo _navigation;
    private readonly Type _facetBase;
    private readonly JsonSerializerOptions _ordinaryJson;
    private readonly string _parentKey;

    private ODataFacetConverter(PropertyInfo navigation, Type facetBase, JsonSerializerOptions ordinaryJson)
    {
        _navigation = navigation;
        _facetBase = facetBase;
        _ordinaryJson = ordinaryJson;
        _parentKey = typeof(TEntity).Name + "_Id";
    }

    internal static JsonSerializerOptions CreateOptions(JsonSerializerOptions ordinaryJson)
    {
        var navigation = typeof(TEntity).GetProperty("Facets");
        if (!typeof(Entity).IsAssignableFrom(typeof(TEntity)) || navigation?.SetMethod is null
            || !navigation.PropertyType.IsGenericType
            || navigation.PropertyType.GetGenericTypeDefinition() != typeof(List<>))
        {
            return ordinaryJson;
        }

        var facetBase = navigation.PropertyType.GetGenericArguments()[0];
        if (!typeof(Facet).IsAssignableFrom(facetBase))
        {
            return ordinaryJson;
        }

        var options = new JsonSerializerOptions(ordinaryJson);
        options.Converters.Add(new ODataFacetConverter<TEntity>(navigation, facetBase, ordinaryJson));
        return options;
    }

    public override TEntity? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        var entity = root.Deserialize<TEntity>(_ordinaryJson);
        if (entity is not Entity parent || !root.TryGetProperty("Facets", out var facets)
            || facets.ValueKind == JsonValueKind.Null)
        {
            return entity;
        }

        if (facets.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Expected an array of Opcenter facets.");
        }

        var rows = (IList)Activator.CreateInstance(_navigation.PropertyType, facets.GetArrayLength())!;
        foreach (var row in facets.EnumerateArray())
        {
            if (row.ValueKind != JsonValueKind.Object)
            {
                throw new JsonException("Expected an Opcenter facet object.");
            }

            var name = row.TryGetProperty(nameof(Entity.EntityType), out var field) ? field.GetString() : null;
            var type = StandardFacetTypes.Resolve(_facetBase, name);
            var facet = (Facet)row.Deserialize(type, _ordinaryJson)!;
            // Some Apps publish Material, MaterialLot and MaterialTrackingUnitAggregate with a MAT_ prefix.
            if (row.TryGetProperty(_parentKey, out var id) || row.TryGetProperty("MAT_" + _parentKey, out id))
            {
                facet.ParentId = id.Deserialize<Guid?>();
            }
            else if (parent.Id != Guid.Empty)
            {
                facet.ParentId = parent.Id;
            }

            rows.Add(facet);
        }

        _navigation.SetValue(entity, rows);
        return entity;
    }

    public override void Write(Utf8JsonWriter writer, TEntity value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value, _ordinaryJson);
}
