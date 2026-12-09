namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Exports the current Automation Configuration in CSV format.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class ExportAutomationConfig
    : AppCommandBase<ExportAutomationConfig, ExportAutomationConfig.Request, ExportAutomationConfig.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ExportAutomationConfig(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ExportAutomationConfig.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by ExportAutomationConfig.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The byte array of the current Automation Configuration in CSV format. Maximum length: 2147483647
        /// </summary>
        public byte[]? Content { get; init; }
    }
}
