using Opcenter.Sdk.MasterData.Entitys.Types.QEMigration_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.QEMigration;

/// <summary>
/// Migrate (visual) characteristic failure associations
/// </summary>
[OpcenterApp(OpcenterApps.QEMigration)]
public sealed class QEMigration_MigrateCharacteristicFailureAssociation
    : AppCommandBase<QEMigration_MigrateCharacteristicFailureAssociation, QEMigration_MigrateCharacteristicFailureAssociation.Request, QEMigration_MigrateCharacteristicFailureAssociation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public QEMigration_MigrateCharacteristicFailureAssociation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for QEMigration_MigrateCharacteristicFailureAssociation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Migration options
        /// </summary>
        public MigrationOptions? Options { get; init; }

        /// <summary>
        /// Migration filter
        /// </summary>
        public MigrationFilter? Filter { get; init; }
    }

    /// <summary>
    /// The result returned by QEMigration_MigrateCharacteristicFailureAssociation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of migration result
        /// </summary>
        public List<MigrationResult>? Results { get; init; }
    }
}
