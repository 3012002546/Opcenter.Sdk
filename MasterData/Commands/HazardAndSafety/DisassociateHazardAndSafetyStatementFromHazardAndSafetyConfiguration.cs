namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Disassociates a Hazard And Safety Statement from a Hazard And Safety Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class DisassociateHazardAndSafetyStatementFromHazardAndSafetyConfiguration
    : AppCommandBase<DisassociateHazardAndSafetyStatementFromHazardAndSafetyConfiguration, DisassociateHazardAndSafetyStatementFromHazardAndSafetyConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateHazardAndSafetyStatementFromHazardAndSafetyConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateHazardAndSafetyStatementFromHazardAndSafetyConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="statementId">
        /// The primary key identifier of the Hazard And Safety Statement that will be disassociated from the
        /// Hazard And Safety Configuration.
        /// </param>
        /// <param name="configurationId">
        /// The primary key identifier of the Hazard And Safety Configuration from which the Hazard And Safety
        /// Statement will be disassociated.
        /// </param>
        public Request(Guid statementId, Guid configurationId)
        {
            StatementId = statementId;
            ConfigurationId = configurationId;
        }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Statement that will be disassociated from the
        /// Hazard And Safety Configuration.
        /// </summary>
        public Guid StatementId { get; }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Configuration from which the Hazard And Safety
        /// Statement will be disassociated.
        /// </summary>
        public Guid ConfigurationId { get; }
    }
}
