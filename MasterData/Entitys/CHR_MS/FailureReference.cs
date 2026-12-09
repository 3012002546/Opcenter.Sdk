namespace Opcenter.Sdk.MasterData.Entitys.CHR_MS;

/// <summary>
/// Contains information on Failures associated with Quality Characteristics.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class FailureReference : Entity<FailureReference>
{
    /// <summary>
    /// -
    /// </summary>
    public CharacteristicSpecification? CharacteristicSpecification { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.DEF_MS.Apps.WorkInstruction.Failure? Failure { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by CharacteristicSpecification.
    /// </summary>
    public Guid? CharacteristicSpecification_Id { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by Failure.
    /// </summary>
    public Guid? Failure_Id { get; set; }
}
