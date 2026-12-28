namespace Opcenter.Sdk;

/// <summary>
/// An OData property or parameter. Type names are namespace-qualified, including Collection(...).
/// A null facet indicates no specific constraint was supplied.
/// </summary>
public sealed record PropertyMetadata(string Name, string Type, bool Nullable,
    int? MaxLength = null, int? Precision = null, int? Scale = null);

/// <summary>
/// A structured type with inherited fields, navigation properties and keys.
/// </summary>
public sealed record EntityMetadata(string Name, string? BaseType, IReadOnlyList<string> Keys,
    IReadOnlyList<PropertyMetadata> Properties, IReadOnlyList<PropertyMetadata> NavigationProperties);

/// <summary>
/// The published URL segment and the entity type it exposes.
/// </summary>
public sealed record EntitySetMetadata(string Name, EntityMetadata EntityType);

/// <summary>
/// An OData function or action declaration, not proof of a callable OP endpoint.
/// </summary>
public sealed record OperationMetadata(string Name, bool IsBound, IReadOnlyList<PropertyMetadata> Parameters,
    string? ReturnType)
{
    /// <summary>
    /// The names exposed by the entity container for this particular overload.
    /// </summary>
    public IReadOnlyList<string> Imports { get; init; } = Array.Empty<string>();
}

/// <summary>
/// A named enumeration with its member names and numeric values.
/// </summary>
public sealed record EnumMetadata(string Name, IReadOnlyDictionary<string, long> Members);

/// <summary>
/// The schema of one App. No business records, credentials or raw XML are retained.
/// </summary>
public sealed record OpcenterMetadata(string App, IReadOnlyList<EntitySetMetadata> EntitySets,
    IReadOnlyList<EntityMetadata> EntityTypes, IReadOnlyList<EntityMetadata> ComplexTypes,
    IReadOnlyList<EnumMetadata> EnumTypes, IReadOnlyList<OperationMetadata> Functions,
    IReadOnlyList<OperationMetadata> Actions)
{
    /// <summary>
    /// Resolves the exact published entity set name, including any alias.
    /// </summary>
    public EntityMetadata? GetEntity(string entitySet) =>
        EntitySets.FirstOrDefault(set => set.Name == entitySet)?.EntityType;
}
