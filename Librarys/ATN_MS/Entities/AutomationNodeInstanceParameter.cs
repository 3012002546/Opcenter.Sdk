using System.Text.Json.Serialization;
using Opcenter.Sdk.Librarys.ATN_MS.Reading;

namespace Opcenter.Sdk.Librarys.ATN_MS.Entities;

/// <summary>
/// Defines an automation parameter for the Automation Node Instance.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public class AutomationNodeInstanceParameter : Entity<AutomationNodeInstanceParameter>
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
    public AutomationNodeInstance? AutomationNodeInstance { get; set; }

    /// <summary>
    /// A navigation property to access the related entity.
    /// </summary>
    public AutomationNodeTypeParameter? AutomationNodeTypeParameter { get; set; }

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

    /// <summary>
    /// The logical deletion value of the related AutomationNodeInstance used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? AutomationNodeInstance_IsDeleted { get; set; }

    /// <summary>
    /// The logical deletion value of the related AutomationNodeTypeParameter used by the database relationship.
    /// </summary>
    [JsonIgnore]
    [PublishedIn]
    public long? AutomationNodeTypeParameter_IsDeleted { get; set; }
}
