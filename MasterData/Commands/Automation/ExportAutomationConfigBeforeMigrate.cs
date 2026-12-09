namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Exports the Automation Configuration from previous version in CSV format before migration.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class ExportAutomationConfigBeforeMigrate
    : AppCommandBase<ExportAutomationConfigBeforeMigrate, ExportAutomationConfigBeforeMigrate.Request, ExportAutomationConfigBeforeMigrate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ExportAutomationConfigBeforeMigrate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ExportAutomationConfigBeforeMigrate.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by ExportAutomationConfigBeforeMigrate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The byte array of the previous Automation Configuration in CSV format. Maximum length: 2147483647
        /// </summary>
        public byte[]? Content { get; init; }

        /// <summary>
        /// The warning message shown to the user when the export is not necessary before migration. Maximum
        /// length: 255
        /// </summary>
        public string? WarningMessage { get; init; }
    }
}
