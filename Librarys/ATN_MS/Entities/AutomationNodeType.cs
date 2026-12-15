using Opcenter.Sdk.Librarys.ATN_MS.Reading;

namespace Opcenter.Sdk.Librarys.ATN_MS.Entities;

/// <summary>
/// Defines a template for the Automation Node Entities.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public class AutomationNodeType : Entity<AutomationNodeType>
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
    public bool? IsCurrent { get; set; }

    /// <summary>
    /// The natural key identifier of the Automation Node Type. The only characters supported are alphanumeric
    /// and underscore. Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The activation status of the Automation Node Type.
    /// </summary>
    public ActivationStatus_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types? ActivationStatus { get; set; }

    /// <summary>
    /// Additional information on the Automation Node Type.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The name assigned to the Automation Node Type. The only characters supported are alphanumeric and
    /// underscore.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter AutomationNodeInstances field.
    /// </summary>
    public List<AutomationNodeInstance>? AutomationNodeInstances { get; set; }

    /// <summary>
    /// The Opcenter Parameters field.
    /// </summary>
    [PublishedIn(OpcenterApps.Automation, OpcenterApps.ProcessHistorian, OpcenterApps.WIForOPCUA)]
    public List<AutomationNodeTypeParameter>? Parameters { get; set; }
}
