using Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.AuditTrail;

/// <summary>
/// Updates Signature Configurations belonging to a Scenario Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.AuditTrail)]
public sealed class UpdateSignatureConfigurations
    : AppCommandBase<UpdateSignatureConfigurations, UpdateSignatureConfigurations.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSignatureConfigurations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSignatureConfigurations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="scenarioConfigurationId">
        /// The primary key identifier of the Scenario Configuration that owns the Signatures
        /// </param>
        /// <param name="signatureConfigurations">
        /// The list of Signature Configurations to update.
        /// </param>
        public Request(
            Guid scenarioConfigurationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Contracts.SignatureConfigurationsParameterTypeUpdate> signatureConfigurations)
        {
            ArgumentNullException.ThrowIfNull(signatureConfigurations);

            ScenarioConfigurationId = scenarioConfigurationId;
            SignatureConfigurations = signatureConfigurations;
        }

        /// <summary>
        /// The primary key identifier of the Scenario Configuration that owns the Signatures
        /// </summary>
        public Guid ScenarioConfigurationId { get; }

        /// <summary>
        /// The list of Signature Configurations to update.
        /// </summary>
        public List<SignatureConfigurationsParameterTypeUpdate> SignatureConfigurations { get; }
    }
}
