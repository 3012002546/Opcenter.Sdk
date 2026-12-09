namespace Opcenter.Sdk.MasterData.Commands.AuditTrail;

/// <summary>
/// Deletes signature configurations belonging to a ScenarioConfiguration entity.
/// </summary>
[OpcenterApp(OpcenterApps.AuditTrail)]
public sealed class DeleteSignatureConfigurations
    : AppCommandBase<DeleteSignatureConfigurations, DeleteSignatureConfigurations.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteSignatureConfigurations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteSignatureConfigurations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="scenarioConfigurationId">
        /// The primary key identifier of the Scenario Configuration that owns the Signatures.
        /// </param>
        /// <param name="signatureConfigurationIds">
        /// The primary key identifiers of the Signature Configurations to delete.
        /// </param>
        public Request(Guid scenarioConfigurationId, List<Guid> signatureConfigurationIds)
        {
            ArgumentNullException.ThrowIfNull(signatureConfigurationIds);

            ScenarioConfigurationId = scenarioConfigurationId;
            SignatureConfigurationIds = signatureConfigurationIds;
        }

        /// <summary>
        /// The primary key identifier of the Scenario Configuration that owns the Signatures.
        /// </summary>
        public Guid ScenarioConfigurationId { get; }

        /// <summary>
        /// The primary key identifiers of the Signature Configurations to delete.
        /// </summary>
        public List<Guid> SignatureConfigurationIds { get; }
    }
}
