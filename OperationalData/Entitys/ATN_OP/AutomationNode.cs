namespace Opcenter.Sdk.OperationalData.Entitys.ATN_OP;

/// <summary>
/// Defines an Automation Node, created after the activate of the entities to CPM.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public class AutomationNode : Entity<AutomationNode>
{
    /// <summary>
    /// The Opcenter NodeId field.
    /// </summary>
    public string? NodeId { get; set; }

    /// <summary>
    /// The natural key identifier of the Automation Node. The only characters supported are alphanumeric and
    /// underscore. Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The name assigned to the Automation Node. The only characters supported are alphanumeric and
    /// underscore.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Automation Node.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The natural key identifier of the Automation Node Type associated to the Automation Node. Maximum
    /// length: 255
    /// </summary>
    public string? AutomationNodeTypeNId { get; set; }
}
