namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Deletes a Signal Rule Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class DeleteSignalRuleConfigurations
    : AppCommandBase<DeleteSignalRuleConfigurations, DeleteSignalRuleConfigurations.Request, DeleteSignalRuleConfigurations.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteSignalRuleConfigurations(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteSignalRuleConfigurations.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// List of primary key identifiers of the Signal Rule Configurations to be deleted.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by DeleteSignalRuleConfigurations.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of primary key identifiers of the deleted Signal Rule Configurations.
        /// </summary>
        public List<Guid>? DeletedSignalRuleConfigurationIds { get; init; }

        /// <summary>
        /// List of primary key identifiers of the not deleted Signal Rule Configurations.
        /// </summary>
        public List<Guid>? NotDeletedSignalRuleConfigurationIds { get; init; }
    }
}
