using Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.AuditTrail;

/// <summary>
/// Adds Signature Configurations to a Scenario Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.AuditTrail)]
public sealed class CreateSignatureConfigurations
    : AppCommandBase<CreateSignatureConfigurations, CreateSignatureConfigurations.Request, CreateSignatureConfigurations.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateSignatureConfigurations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateSignatureConfigurations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="scenarioConfigurationId">
        /// The primary key identifier of the ScenarioConfiguration entity.
        /// </param>
        /// <param name="signatureConfigurations">
        /// The list of SignatureConfiguration entities to add.
        /// </param>
        public Request(
            Guid scenarioConfigurationId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Contracts.SignatureConfigurationsParameterTypeCreate> signatureConfigurations)
        {
            ArgumentNullException.ThrowIfNull(signatureConfigurations);

            ScenarioConfigurationId = scenarioConfigurationId;
            SignatureConfigurations = signatureConfigurations;
        }

        /// <summary>
        /// The primary key identifier of the ScenarioConfiguration entity.
        /// </summary>
        public Guid ScenarioConfigurationId { get; }

        /// <summary>
        /// The list of SignatureConfiguration entities to add.
        /// </summary>
        public List<SignatureConfigurationsParameterTypeCreate> SignatureConfigurations { get; }
    }

    /// <summary>
    /// The result returned by CreateSignatureConfigurations.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the primary key identifiers of the added SignatureConfiguration entities.
        /// </summary>
        public List<Guid>? SignatureConfigurationIds { get; init; }
    }
}
