namespace Opcenter.Sdk;

/// <summary>
/// Specifies the publishing App for an entity, command, or Reading Function.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public sealed class OpcenterAppAttribute : Attribute
{
    /// <summary>
    /// Associates a type with the specified App route segment.
    /// </summary>
    /// <param name="name">
    /// The App name used as the OData route segment.
    /// </param>
    public OpcenterAppAttribute(string name)
    {
        Name = name;
    }

    /// <summary>
    /// Associates a shared entity with its default App and published EntitySet name.
    /// </summary>
    public OpcenterAppAttribute(string name, string entitySet) : this(name)
    {
        EntitySet = entitySet;
    }

    /// <summary>
    /// The App name used in the OData route.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The published EntitySet name when it differs from the CLR type name.
    /// </summary>
    public string? EntitySet { get; }
}
