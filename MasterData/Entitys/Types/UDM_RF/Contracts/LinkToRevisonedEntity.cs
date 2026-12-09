namespace Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

/// <summary>
/// Represents the LinkToRevisonedEntity value used by Opcenter.
/// </summary>
public class LinkToRevisonedEntity : Entity
{
    /// <summary>
    /// The Opcenter NId field.
    /// </summary>
    public string? NId { get; set; }

    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }
}
