using System.Reflection;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal static partial class FacetTables
{
    internal sealed record Table(Type Root, Type FacetType, string Name, string ParentId, string ParentIsDeleted);

    internal static readonly IReadOnlyDictionary<Type, Table> ByFacet;
    private static readonly IReadOnlyDictionary<Type, Table> ByRoot;

    static FacetTables()
    {
        var tables = GetTables();
        ByFacet = tables.ToDictionary(table => table.FacetType);
        ByRoot = tables.ToDictionary(table => table.Root);
    }

    private static Table For<TRoot, TFacet>(string name, string id, string marker)
        where TRoot : Entity
        where TFacet : Facet<TRoot>, new()
    {
        return new Table(typeof(TRoot), typeof(TFacet), name, id, marker);
    }

    internal static bool ConfigureColumn(Type type, PropertyInfo property, EntityColumnInfo column)
    {
        if (property.Name == "Facets" && ByRoot.ContainsKey(type))
        {
            column.IsIgnore = true;
            column.Navigat = new Navigate(NavigateType.Dynamic, OpcenterEntityMappings.ToChildren(
                nameof(Facet.ParentId), nameof(Facet.ParentIsDeleted)));
            return true;
        }

        if (!ByFacet.TryGetValue(type, out var table))
        {
            return false;
        }

        column.IsOnlyIgnoreInsert = true;
        column.IsOnlyIgnoreUpdate = true;
        switch (property.Name)
        {
            case nameof(Facet.Id):
                column.IsPrimarykey = true;
                break;
            case nameof(Facet.ParentId):
                column.DbColumnName = table.ParentId;
                column.IsNullable = true;
                break;
            case nameof(Facet.ParentIsDeleted):
                column.DbColumnName = table.ParentIsDeleted;
                column.IsNullable = true;
                break;
            case nameof(Facet.MaterializedFacet):
                column.DbColumnName = nameof(Facet.Discriminator);
                column.SqlParameterDbType = typeof(FacetConverter<>).MakeGenericType(type);
                break;
            case nameof(Facet.Discriminator):
            case nameof(Entity.ConcurrencyToken):
                column.IsIgnore = true;
                break;
            default:
                // Parent references and OP aliases are supplied after Includes has matched the rows.
                column.IsIgnore = property.DeclaringType != typeof(Entity);
                break;
        }

        return true;
    }
}
