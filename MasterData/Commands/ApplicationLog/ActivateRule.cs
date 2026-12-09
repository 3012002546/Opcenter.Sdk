namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Command to Activate a Rule.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class ActivateRule
    : AppCommandBase<ActivateRule, ActivateRule.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ActivateRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ActivateRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Rule to be activated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Rule to be activated.
        /// </summary>
        public Guid Id { get; }
    }
}
