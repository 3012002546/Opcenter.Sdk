namespace Opcenter.Sdk.MasterData.Entitys.DEF_MS;

/// <summary>
/// Represents Child Failures List
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public class FailureChild : Entity<FailureChild>
{
    /// <summary>
    /// -
    /// </summary>
    public Failure? FailureParent { get; set; }

    /// <summary>
    /// The primary key identifier of the ChildFailure Maximum length: 255
    /// </summary>
    public string? FailureChildNId { get; set; }

    /// <summary>
    /// Revision of the ChildFailure
    /// </summary>
    public string? FailureChildRevision { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by FailureParent.
    /// </summary>
    public Guid? FailureParent_Id { get; set; }
}
