namespace Opcenter.Sdk.MasterData.Commands.AuditTrail;

/// <summary>
/// Freezes an Electronic Signature ScenarioCofiguration entity.
/// </summary>
[OpcenterApp(OpcenterApps.AuditTrail)]
public sealed class FreezeScenarioConfiguration
    : AppCommandBase<FreezeScenarioConfiguration, FreezeScenarioConfiguration.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeScenarioConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeScenarioConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Scenario Configuration to be frozen.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Scenario Configuration to be frozen.
        /// </summary>
        public Guid Id { get; }
    }
}
