namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// True if the data of Automation Gateway need to be migrated, false otherwise.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class IsMigrationNecessary
    : AppCommandBase<IsMigrationNecessary, IsMigrationNecessary.Request, IsMigrationNecessary.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public IsMigrationNecessary(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for IsMigrationNecessary.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by IsMigrationNecessary.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// True if it is necessary to migrate the configuration, false otherwise.
        /// </summary>
        public bool? MigrationToBeDone { get; init; }

        /// <summary>
        /// True if it is necessary to activate the configuration to align Automation Gateway Server.
        /// </summary>
        public bool? ActivationToBeDone { get; init; }
    }
}
