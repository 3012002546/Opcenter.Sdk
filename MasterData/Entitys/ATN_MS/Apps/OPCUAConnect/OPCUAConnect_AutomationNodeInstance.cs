using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.ATN_MS.Apps.OPCUAConnect;

/// <summary>
/// Defines an Automation Node Instance.
/// </summary>
[OpcenterApp(OpcenterApps.OPCUAConnect)]
public class OPCUAConnect_AutomationNodeInstance : Entity<OPCUAConnect_AutomationNodeInstance>
{
    /// <summary>
    /// The Opcenter Revision field.
    /// </summary>
    public string? Revision { get; set; }

    /// <summary>
    /// The Opcenter SourceRevision field.
    /// </summary>
    public string? SourceRevision { get; set; }

    /// <summary>
    /// The Opcenter IsCurrent field.
    /// </summary>
    public bool IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Automation Node Instance. The only characters supported are
    /// alphanumeric and underscore. Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Automation Node Instance. The only characters supported are alphanumeric and
    /// underscore.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Automation Node Instance.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The activation status of the Automation Node Instance.
    /// </summary>
    public ActivationStatus_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types? ActivationStatus { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public OPCUAConnect_AutomationNodeType? AutomationNodeType { get; set; }

    /// <summary>
    /// The natural key identifier of the connection. Maximum length: 255
    /// </summary>
    public string? ChannelNId { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by AutomationNodeType.
    /// </summary>
    public Guid? AutomationNodeType_Id { get; set; }
}
