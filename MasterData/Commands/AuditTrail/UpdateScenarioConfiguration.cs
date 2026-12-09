namespace Opcenter.Sdk.MasterData.Commands.AuditTrail;

/// <summary>
/// Updates an Electronic Signature ScenarioConfiguration entity.
/// </summary>
[OpcenterApp(OpcenterApps.AuditTrail)]
public sealed class UpdateScenarioConfiguration
    : AppCommandBase<UpdateScenarioConfiguration, UpdateScenarioConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateScenarioConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateScenarioConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the ScenarioConfiguration entity to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the ScenarioConfiguration entity to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Additional information on the ScenarioConfiguration entity. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The name to be assigned to the ScenarioConfiguration entity. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Allows the user to sign a scenario as a specific user and as member of different roles.
        /// </summary>
        public bool? MultipleSignaturesFromSameUser { get; init; }
    }
}
