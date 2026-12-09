namespace Opcenter.Sdk.MasterData.Entitys.CHR_MS;

/// <summary>
/// Describes the Criticality of a Characteristic Specification.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public class Criticality : Entity<Criticality>
{
    /// <summary>
    /// Natural Identifier of the Criticality. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Name of the Criticality.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Description of the Criticality.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Flag indicating if the Unit of Measure has been created by the system. If set to true, the Unit of
    /// Measure cannot be deleted.
    /// </summary>
    public bool IsSystemDefined { get; set; }
}
