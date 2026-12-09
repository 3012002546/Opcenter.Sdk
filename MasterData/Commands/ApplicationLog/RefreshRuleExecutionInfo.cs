namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Refreshes the rule execution information.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class RefreshRuleExecutionInfo
    : AppCommandBase<RefreshRuleExecutionInfo, RefreshRuleExecutionInfo.Request, RefreshRuleExecutionInfo.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public RefreshRuleExecutionInfo(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for RefreshRuleExecutionInfo.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Rule.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Rule.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by RefreshRuleExecutionInfo.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Rule.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
