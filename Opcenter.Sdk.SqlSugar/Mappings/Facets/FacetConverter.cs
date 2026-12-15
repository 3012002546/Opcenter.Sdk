using System.Data;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

// Dynamic Includes reads the entire facet row. The converter runs before SqlSugar
// assigns the resulting base-class list to the parent navigation property.
internal sealed class FacetConverter<TFacet> : ISugarDataConverter where TFacet : Facet, new()
{
    public T QueryConverter<T>(IDataRecord record, int index)
    {
        var row = new FacetRow(record);
        // Dynamic Includes may fetch historical rows before matching the parent keys.
        // Never invoke a site reader on a logically deleted extension.
        if (row.Get<long>("IsDeleted") != 0)
        {
            return default!;
        }

        var result = OpcenterFacets.Read<TFacet>(row.Get<string?>("EntityType"), row);
        result.Discriminator = record.GetString(index);
        return (T)(object)result;
    }

    public SugarParameter ParameterConverter<T>(object value, int index)
    {
        throw new NotSupportedException("Use the Opcenter command to modify a facet.");
    }
}
