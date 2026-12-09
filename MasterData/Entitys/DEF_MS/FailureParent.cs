namespace Opcenter.Sdk.MasterData.Entitys.DEF_MS;

/// <summary>
/// Represents Parent Failures List
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public class FailureParent : Entity<FailureParent>
{
    /// <summary>
    /// -
    /// </summary>
    public Failure? FailureChild { get; set; }

    /// <summary>
    /// The primary key identifier of the ParentFailure Maximum length: 255
    /// </summary>
    public string? FailureParentNId { get; set; }

    /// <summary>
    /// Revision of the ParentFailure
    /// </summary>
    public string? FailureParentRevision { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by FailureChild.
    /// </summary>
    public Guid? FailureChild_Id { get; set; }
}
