namespace Opcenter.Sdk.MasterData.Entitys.CT_MS;

/// <summary>
/// Represents the mapping between a MES status and a Control System status.
/// </summary>
public class ControlSystemStatusMapping : Entity
{
    /// <summary>
    /// The natural key identifier of the mapping. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the mapping.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description of the mapping that is how a particular MES status has been mapped with the given
    /// Control System Status/es.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The name of the status in MES system. Maximum length: 255
    /// </summary>
    public string? StatusName { get; set; }

    /// <summary>
    /// The name of the status in the Control System. Maximum length: 255
    /// </summary>
    public string? ControlSystemStatusName { get; set; }

    /// <summary>
    /// The name of the action that makes the MES and the control system status change. Maximum length: 255
    /// </summary>
    public string? Verb { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by TaskType.
    /// </summary>
    public Guid? TaskType_Id { get; set; }
}
