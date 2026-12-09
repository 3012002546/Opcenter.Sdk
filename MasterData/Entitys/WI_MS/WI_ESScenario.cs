using Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.WI_MS;

/// <summary>
/// Represents the relationship from WorkInstructionDefition with Electronic Signature
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class WI_ESScenario : Entity<WI_ESScenario>
{
    /// <summary>
    /// The type of the Work Instruction Step. Maximum length: 255
    /// </summary>
    public string? WIElement_Type { get; set; }

    /// <summary>
    /// The NId of the Work Instruction Step along with its Section NId in the format of
    /// &lt;Section_NId.Step_NId&gt;. Maximum length: 512
    /// </summary>
    public string? WIElement_NId { get; set; }

    /// <summary>
    /// Defines the logical link of the Step with an Electronic Signature Scenario.
    /// </summary>
    public ScenarioConfigurationValueType_Siemens_SimaticIT_MasterData_ES_MS_MSModel_Types? ScenarioConfiguration { get; set; }

    /// <summary>
    /// The primary key identifier of the Work Instruction Definition.
    /// </summary>
    public Guid WorkInstructionDefinitionId { get; set; }
}
