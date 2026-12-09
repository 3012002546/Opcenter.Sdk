namespace Opcenter.Sdk;

/// <summary>
/// Holds the common identifier of an Opcenter entity or view.
/// </summary>
public abstract class EntityBase
{
    /// <summary>
    /// The primary key returned by Opcenter for the entity or view row.
    /// </summary>
    public Guid Id { get; set; }
}
