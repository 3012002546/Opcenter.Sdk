using System.Reflection;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal abstract class OpcenterEntityMappings
{
    private static readonly OpcenterEntityMappings[] MappingGroups =
        typeof(OpcenterEntityMappings).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && typeof(OpcenterEntityMappings).IsAssignableFrom(type))
            .Select(type => (OpcenterEntityMappings)Activator.CreateInstance(type, nonPublic: true)!)
            .ToArray();

    private static readonly IReadOnlyDictionary<Type, OpcenterEntityMappings> MappingsByEntity =
        MappingGroups
            .SelectMany(mapping => mapping.Tables.Keys.Select(entityType => (EntityType: entityType, Mapping: mapping)))
            .ToDictionary(entry => entry.EntityType, entry => entry.Mapping);

    private static readonly IReadOnlyDictionary<(Type Entity, string Property), string> OwnedColumnNamesByProperty =
        MappingGroups.SelectMany(mapping => mapping.OwnedColumnNames)
            .ToDictionary(entry => entry.Key, entry => entry.Value);

    protected abstract IReadOnlyDictionary<Type, string> Tables { get; }

    protected virtual IReadOnlyDictionary<string, Action<EntityColumnInfo>>? ColumnOverrides => null;

    protected virtual IReadOnlyDictionary<(Type Entity, string Property), string>? Navigations => null;

    protected virtual IReadOnlySet<(Type Entity, string Property)>? OwnedProperties => null;

    protected virtual IEnumerable<KeyValuePair<(Type Entity, string Property), string>> OwnedColumnNames =>
        Enumerable.Empty<KeyValuePair<(Type Entity, string Property), string>>();

    internal static void ConfigureTable(Type entityType, EntityInfo entity)
    {
        if (MappingsByEntity.TryGetValue(entityType, out var mapping))
        {
            entity.DbTableName = mapping.Tables[entityType];
        }
    }

    internal static void ConfigureOwnedColumns(EntityInfo entity)
    {
        if (!MappingsByEntity.TryGetValue(entity.Type, out var mapping) || mapping.OwnedProperties is not { } ownedProperties)
        {
            return;
        }

        var parents = entity.Columns
            .Where(column => ownedProperties.Contains((entity.Type, column.PropertyName)))
            .ToArray();

        foreach (var parent in parents)
        {
            if (entity.Columns.Any(column => column.ForOwnsOnePropertyInfo == parent.PropertyInfo))
            {
                continue;
            }

            parent.IsIgnore = true;
            parent.IsOwnsOne = true;

            var valueType = parent.PropertyInfo.PropertyType;
            var insertIndex = entity.Columns.IndexOf(parent);
            foreach (var property in valueType.GetProperties())
            {
                if (!OwnedColumnNamesByProperty.TryGetValue((valueType, property.Name), out var columnName))
                {
                    continue;
                }

                var column = new EntityColumnInfo
                {
                    PropertyInfo = property,
                    PropertyName = property.Name,
                    UnderType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType,
                    EntityName = entity.EntityName,
                    DbTableName = entity.DbTableName,
                    ForOwnsOnePropertyInfo = parent.PropertyInfo
                };
                ConfigureOwnedColumn(property, column, columnName);
                entity.Columns.Insert(insertIndex++, column);
            }
        }
    }

    internal static void ConfigureColumn(PropertyInfo property, EntityColumnInfo column)
    {
        var entityType = property.ReflectedType;
        if (entityType is null)
        {
            return;
        }

        var key = (entityType, property.Name);

        if (OwnedColumnNamesByProperty.TryGetValue(key, out var columnName))
        {
            ConfigureOwnedColumn(property, column, columnName);
            return;
        }

        if (!MappingsByEntity.TryGetValue(entityType, out var mapping))
        {
            return;
        }

        if (property.Name == nameof(EntityBase.Id))
        {
            column.IsIgnore = false;
            column.DbColumnName = nameof(EntityBase.Id);
            column.IsPrimarykey = true;
            column.IsIdentity = false;
            column.IsNullable = false;
            return;
        }

        if (mapping.Navigations?.TryGetValue((entityType, property.Name), out var navigation) == true)
        {
            column.Navigat = new Navigate(NavigateType.Dynamic, navigation);
            column.IsIgnore = true;
            return;
        }

        var scalarType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        if (!IsScalar(scalarType))
        {
            column.IsIgnore = true;
            return;
        }

        column.DbColumnName = property.Name;
        column.IsNullable = IsNullable(property);
        if (mapping.ColumnOverrides?.TryGetValue(property.Name, out var configure) == true)
        {
            configure(column);
        }
    }

    private static void ConfigureOwnedColumn(PropertyInfo property, EntityColumnInfo column, string columnName)
    {
        column.DbColumnName = columnName;
        column.IsNullable = IsNullable(property);
        column.IsOnlyIgnoreInsert = true;
        column.IsOnlyIgnoreUpdate = true;
    }

    private static bool IsNullable(PropertyInfo property)
    {
        return new NullabilityInfoContext().Create(property).ReadState == NullabilityState.Nullable;
    }

    private static bool IsScalar(Type type)
    {
        return type.IsEnum || Type.GetTypeCode(type) != TypeCode.Object
            || type == typeof(Guid) || type == typeof(DateTimeOffset)
            || type == typeof(TimeSpan) || type == typeof(byte[]);
    }
}
