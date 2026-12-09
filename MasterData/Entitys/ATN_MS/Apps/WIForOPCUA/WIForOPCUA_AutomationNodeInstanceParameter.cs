using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.ATN_MS.Apps.WIForOPCUA;

/// <summary>
/// Defines an automation parameter for the Automation Node Instance.
/// </summary>
[OpcenterApp(OpcenterApps.WIForOPCUA)]
public class WIForOPCUA_AutomationNodeInstanceParameter : Entity<WIForOPCUA_AutomationNodeInstanceParameter>
{
    /// <summary>
    /// The value of the automation parameter. Maximum length: 255
    /// </summary>
    public string? ParameterValue { get; set; }

    /// <summary>
    /// The tag information for the automation parameter of the Automation Node Instance.
    /// </summary>
    public TagAspectType_Siemens_SimaticIT_MasterData_ATN_MS_MSModel_Types? TagAspect { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WIForOPCUA_AutomationNodeInstance? AutomationNodeInstance { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public WIForOPCUA_AutomationNodeTypeParameter? AutomationNodeTypeParameter { get; set; }

    /// <summary>
    /// The values of the Automation Node Instance Parameter in case of Data Type Array. Maximum length: Max
    /// </summary>
    public string? ParameterValues { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by AutomationNodeInstance.
    /// </summary>
    public Guid? AutomationNodeInstance_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by AutomationNodeTypeParameter.
    /// </summary>
    public Guid? AutomationNodeTypeParameter_Id { get; set; }
}
