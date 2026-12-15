using System.Reflection;
using System.Text.Json;
using Opcenter.Sdk.SqlSugar.Mappings.Columns;
using Opcenter.Sdk.SqlSugar.Mappings.ValueObjects;
using global::SqlSugar;

namespace Opcenter.Sdk.SqlSugar.Mappings;

internal abstract class OpcenterEntityMappings
{
    private static readonly IReadOnlyDictionary<Type, OpcenterEntityMappings> MappingsByEntity =
        typeof(OpcenterEntityMappings).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && typeof(OpcenterEntityMappings).IsAssignableFrom(type))
            .Select(type => (OpcenterEntityMappings)Activator.CreateInstance(type, nonPublic: true)!)
            .SelectMany(mapping => mapping.Tables.Keys.Select(entityType => (EntityType: entityType, Mapping: mapping)))
            .ToDictionary(entry => entry.EntityType, entry => entry.Mapping);

    protected abstract IReadOnlyDictionary<Type, string> Tables { get; }

    protected virtual IReadOnlyDictionary<string, Action<EntityColumnInfo>>? ColumnOverrides => null;

    protected virtual IReadOnlyDictionary<(Type Entity, string Property), string>? Navigations => null;

    protected virtual IReadOnlyDictionary<(Type Entity, string Property), Func<Navigate>>? AssociationNavigations => null;

    protected virtual IReadOnlySet<(Type Entity, string Property)>? OwnedProperties => null;

    protected virtual IReadOnlyDictionary<(Type Entity, string Property), bool>? DatabaseNullability => null;

    internal static void ConfigureTable(Type entityType, EntityInfo entity)
    {
        if (MappingsByEntity.TryGetValue(entityType, out var mapping))
        {
            entity.DbTableName = mapping.Tables[entityType];
        }
        else if (FacetTables.ByFacet.TryGetValue(entityType, out var table))
        {
            entity.DbTableName = table.Name;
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
                var columnName = ColumnNameOverrides.Find(entity.Type, $"{parent.PropertyName}.{property.Name}")
                    ?? OwnedColumnNames.Find(valueType, property.Name, parent.PropertyName);
                if (columnName is null)
                {
                    continue;
                }

                var column = new EntityColumnInfo
                {
                    PropertyInfo = property,
                    // SqlSugar keys column names by the owning entity and this metadata name.
                    PropertyName = parent.PropertyName + "$" + property.Name,
                    UnderType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType,
                    EntityName = entity.EntityName,
                    DbTableName = entity.DbTableName,
                    ForOwnsOnePropertyInfo = parent.PropertyInfo
                };
                ConfigureOwnedColumn(property, column, columnName);
                NavigationProjection.Register(entity.DbTableName, columnName, column.PropertyName);
                entity.Columns.Insert(insertIndex++, column);
            }
        }
    }

    internal static void ConfigureColumn(PropertyInfo property, EntityColumnInfo column)
    {
        var entityType = property.ReflectedType;
        if (entityType is null || FacetTables.ConfigureColumn(entityType, property, column))
        {
            return;
        }

        var columnName = OwnedColumnNames.Find(entityType, property.Name);
        if (columnName is not null)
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

        if (mapping.CreateNavigation(entityType, property.Name) is { } navigation)
        {
            column.Navigat = navigation;
            column.IsIgnore = true;
            return;
        }

        var scalarType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        if (!IsScalar(scalarType))
        {
            column.IsIgnore = true;
            return;
        }

        column.DbColumnName = ColumnNameOverrides.Find(entityType, property.Name) ?? property.Name;
        NavigationProjection.Register(mapping.Tables[entityType], column.DbColumnName, property.Name);
        column.IsNullable = mapping.DatabaseNullability?.TryGetValue((entityType, property.Name), out var isNullable) == true
            ? isNullable
            : IsNullable(property);
        if (mapping.ColumnOverrides?.TryGetValue(property.Name, out var configure) == true)
        {
            configure(column);
        }
    }

    private Navigate? CreateNavigation(Type entityType, string propertyName)
    {
        if (AssociationNavigations?.TryGetValue((entityType, propertyName), out var create) == true)
        {
            return create();
        }

        return Navigations?.TryGetValue((entityType, propertyName), out var keys) == true
            ? new Navigate(NavigateType.Dynamic, keys)
            : null;
    }

    protected static string ToParent(string idProperty, string isDeletedProperty)
    {
        return JsonSerializer.Serialize(new[]
        {
            new { m = isDeletedProperty, c = nameof(Entity.IsDeleted) },
            new { m = idProperty, c = nameof(EntityBase.Id) }
        });
    }

    internal static string ToChildren(string idProperty, string isDeletedProperty)
    {
        return JsonSerializer.Serialize(new[]
        {
            new { m = nameof(Entity.IsDeleted), c = isDeletedProperty },
            new { m = nameof(EntityBase.Id), c = idProperty }
        });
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
