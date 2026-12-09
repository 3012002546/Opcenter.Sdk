namespace Opcenter.Sdk.MasterData.Entitys.Types.QEMigration_MS.Contracts;

/// <summary>
/// Filter input parameter for migration command
/// </summary>
public class MigrationFilter
{
    /// <summary>
    /// Filter by NId Maximum length: 255
    /// </summary>
    public string? FailureNId { get; set; }

    /// <summary>
    /// Filter by Id
    /// </summary>
    public Guid? FailureId { get; set; }
}
