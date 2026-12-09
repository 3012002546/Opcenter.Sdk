using Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Reading;

namespace Opcenter.Sdk.MasterData.Entitys.CHR_MS;

/// <summary>
/// Represents the relationship between a Characteristic Representation and an Electronic Signature Scenario.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class CharacteristicRepresentation_ESScenario : Entity<CharacteristicRepresentation_ESScenario>
{
    /// <summary>
    /// Defines the logical link of the Characteristic Representation with an Electronic Signature Scenario.
    /// </summary>
    public ScenarioConfigurationValueType_Siemens_SimaticIT_MasterData_ES_MS_MSModel_Types? ScenarioConfiguration { get; set; }

    /// <summary>
    /// The primary key identifier of the Characteristic Representation.
    /// </summary>
    public Guid CharReprId { get; set; }
}
