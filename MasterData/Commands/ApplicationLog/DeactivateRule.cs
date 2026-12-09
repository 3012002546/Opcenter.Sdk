namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Command to deactivate a Rule.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class DeactivateRule
    : AppCommandBase<DeactivateRule, DeactivateRule.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeactivateRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeactivateRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Rule to be deactivated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Rule to be deactivated.
        /// </summary>
        public Guid Id { get; }
    }
}
