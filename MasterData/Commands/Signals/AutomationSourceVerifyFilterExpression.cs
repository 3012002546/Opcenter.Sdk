namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Calls the AutomationSourceVerifyFilterExpression public command in the Signals App.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class AutomationSourceVerifyFilterExpression
    : AppCommandBase<AutomationSourceVerifyFilterExpression, AutomationSourceVerifyFilterExpression.Request, AutomationSourceVerifyFilterExpression.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AutomationSourceVerifyFilterExpression(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AutomationSourceVerifyFilterExpression.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="filterExpression">
        /// - Maximum length: 4096
        /// </param>
        /// <param name="automationSourceParameters">
        /// -
        /// </param>
        public Request(string filterExpression, List<string> automationSourceParameters)
        {
            ArgumentNullException.ThrowIfNull(filterExpression);
            ArgumentNullException.ThrowIfNull(automationSourceParameters);

            FilterExpression = filterExpression;
            AutomationSourceParameters = automationSourceParameters;
        }

        /// <summary>
        /// - Maximum length: 4096
        /// </summary>
        public string FilterExpression { get; }

        /// <summary>
        /// -
        /// </summary>
        public List<string> AutomationSourceParameters { get; }
    }

    /// <summary>
    /// The result returned by AutomationSourceVerifyFilterExpression.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public int? IndexOfFirstError { get; init; }
    }
}
