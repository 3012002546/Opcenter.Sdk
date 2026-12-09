namespace Opcenter.Sdk.MasterData.Entitys.Types.QEMigration_MS.Contracts;

/// <summary>
/// Output parameter to gather result in migration command
/// </summary>
public class MigrationResult
{
    /// <summary>
    /// NId ofailure (association)evaluated for migration Maximum length: 255
    /// </summary>
    public string FailureNId { get; set; } = string.Empty;

    /// <summary>
    /// Migration outcome for failure (association)
    /// </summary>
    public bool Succeeded { get; set; }

    /// <summary>
    /// Migration report for failure (association) Maximum length: 255
    /// </summary>
    public string? Report { get; set; }
}
