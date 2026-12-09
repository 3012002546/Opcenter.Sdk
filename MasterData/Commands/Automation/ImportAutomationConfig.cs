using Opcenter.Sdk.MasterData.Entitys.Types.ATN_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Imports an Automation Configuration in CSV format.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class ImportAutomationConfig
    : AppCommandBase<ImportAutomationConfig, ImportAutomationConfig.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ImportAutomationConfig(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ImportAutomationConfig.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The byte array of the new Automation Configuration in CSV format. Maximum length: 2147483647
        /// </summary>
        public byte[]? Content { get; init; }

        /// <summary>
        /// Defines the modality in which the import command will be executed.
        /// </summary>
        public ImportMode? Mode { get; init; }
    }
}
