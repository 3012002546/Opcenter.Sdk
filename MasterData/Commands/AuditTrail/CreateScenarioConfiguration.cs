using Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.AuditTrail;

/// <summary>
/// Creates a new Electronic Signature ScenarioCofiguration entity.
/// </summary>
[OpcenterApp(OpcenterApps.AuditTrail)]
public sealed class CreateScenarioConfiguration
    : AppCommandBase<CreateScenarioConfiguration, CreateScenarioConfiguration.Request, CreateScenarioConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateScenarioConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateScenarioConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="validationPolicy">
        /// -
        /// </param>
        /// <param name="nId">
        /// The natural key identifier of the ScenarioConfiguration. Maximum length: 255
        /// </param>
        public Request(global::Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Contracts.ValidationPolicyEnum validationPolicy, string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            ValidationPolicy = validationPolicy;
            NId = nId;
        }

        /// <summary>
        /// The name assigned to the Scenario Configuration. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description assigned to the Scenario Configuration. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Contracts.ValidationPolicyEnum ValidationPolicy { get; }

        /// <summary>
        /// The natural key identifier of the ScenarioConfiguration. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Llist of Signature Configurations to add.
        /// </summary>
        public List<SignatureConfigurationsParameterTypeCreate>? SignatureConfigurations { get; init; }

        /// <summary>
        /// Allows the user to sign a scenario as a specific user and as member of different roles.
        /// </summary>
        public bool? MultipleSignaturesFromSameUser { get; init; }
    }

    /// <summary>
    /// The result returned by CreateScenarioConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Scenario Configuration.
        /// </summary>
        public Guid? ScenarioConfigurationId { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the added Signature Configurations.
        /// </summary>
        public List<Guid>? SignatureConfigurationIds { get; init; }
    }
}
