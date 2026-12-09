namespace Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

/// <summary>
/// The parameter type for setting the attributes of the automation parameters inherited from an Automation
/// Node Type.
/// </summary>
public class ParameterInheritedParameterType
{
    /// <summary>
    /// The primary key identifier of the Automation Node Type Parameter.
    /// </summary>
    public Guid AutomationNodeTypeParameterId { get; set; }

    /// <summary>
    /// Tha tag information for the Automation Node.
    /// </summary>
    public TagAspectParameterType? TagAspect { get; set; }

    /// <summary>
    /// The value of the automation parameter. Maximum length: 255
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public List<string>? ParameterValues { get; set; }
}
