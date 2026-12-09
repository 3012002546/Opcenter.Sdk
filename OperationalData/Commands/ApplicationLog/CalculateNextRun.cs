namespace Opcenter.Sdk.OperationalData.Commands.ApplicationLog;

/// <summary>
/// Calculates the next run for a Rule.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class CalculateNextRun
    : AppCommandBase<CalculateNextRun, CalculateNextRun.Request, CalculateNextRun.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CalculateNextRun(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CalculateNextRun.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ruleNId">
        /// - Maximum length: 255
        /// </param>
        public Request(string ruleNId)
        {
            ArgumentNullException.ThrowIfNull(ruleNId);

            RuleNId = ruleNId;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string RuleNId { get; }
    }

    /// <summary>
    /// The result returned by CalculateNextRun.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public DateTimeOffset? NextRun { get; init; }
    }
}
