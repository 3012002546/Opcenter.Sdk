namespace Opcenter.Sdk.MasterData.Entitys.Types.QEMigration_MS.Contracts;

/// <summary>
/// Options input parameter for migration command
/// </summary>
public class MigrationOptions
{
    /// <summary>
    /// If true remove old failure (association) if a failure with the same NId already exists
    /// </summary>
    public bool CleanFailureWhenDuplicated { get; set; }
}
