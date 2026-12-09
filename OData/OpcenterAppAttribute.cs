namespace Opcenter.Sdk;

/// <summary>
/// Specifies the publishing App for an entity, command, or group of commands.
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
    /// The App name used in the OData route.
    /// </summary>
    public string Name { get; }
}
