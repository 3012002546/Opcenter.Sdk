using Opcenter.Sdk.SqlSugar.Mappings.Columns;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal sealed class AssociationTable
{
    private readonly Type _linkType;
    private readonly Endpoint _left;
    private readonly Endpoint _right;
    private readonly string _matchForeignKeys;

    internal AssociationTable(Type linkType, string table, Endpoint left, Endpoint right)
    {
        _linkType = linkType;
        Table = table;
        _left = left;
        _right = right;

        // SqlSugar uses one Id per end. Filter the link query by both physical key components.
        _matchForeignKeys = $"{MatchEndpoint(left)} AND {MatchEndpoint(right)}";
    }

    internal string Table { get; }

    internal Navigate FromLeft() => new(_linkType, _left.IdProperty, _right.IdProperty, _matchForeignKeys);

    internal Navigate FromRight() => new(_linkType, _right.IdProperty, _left.IdProperty, _matchForeignKeys);

    private string MatchEndpoint(Endpoint endpoint)
    {
        var table = string.Join(".", endpoint.Table.Split('.').Select(part => $"[{part}]"));
        var link = $"[{Table[(Table.LastIndexOf('.') + 1)..]}]";
        var id = ColumnNameOverrides.Find(_linkType, endpoint.IdProperty) ?? endpoint.IdProperty;
        var isDeleted = ColumnNameOverrides.Find(_linkType, endpoint.IsDeletedProperty) ?? endpoint.IsDeletedProperty;
        return $@"EXISTS (
            SELECT 1 FROM {table} AS [related]
            WHERE [related].[Id] = {link}.[{id}]
              AND [related].[IsDeleted] = {link}.[{isDeleted}]
        )";
    }

    internal readonly record struct Endpoint(string Table, string IdProperty, string IsDeletedProperty);
}
