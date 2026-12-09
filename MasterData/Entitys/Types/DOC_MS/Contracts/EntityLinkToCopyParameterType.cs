namespace Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts;

/// <summary>
/// No description provided
/// </summary>
public class EntityLinkToCopyParameterType : Entity
{
    /// <summary>
    /// The Id of the source Linked Entity.
    /// </summary>
    public Guid SourceLinkedEntityId { get; set; }

    /// <summary>
    /// The type of the source Linked Entity. Maximum length: 255
    /// </summary>
    public string? SourceLinkedEntityType { get; set; }

    /// <summary>
    /// The Id of the target Linked Entity.
    /// </summary>
    public Guid TargetLinkedEntityId { get; set; }

    /// <summary>
    /// The type of the target Linked Entity. Maximum length: 255
    /// </summary>
    public string? TargetLinkedEntityType { get; set; }
}
