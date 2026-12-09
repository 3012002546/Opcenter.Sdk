namespace Opcenter.Sdk.MasterData.Commands.Automation;

/// <summary>
/// Migrates the automation entities from the previous version to the current version.
/// </summary>
[OpcenterApp(OpcenterApps.Automation)]
public sealed class MigrateAutomation
    : AppCommandBase<MigrateAutomation, MigrateAutomation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MigrateAutomation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MigrateAutomation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The previous version. Maximum length: 255
        /// </summary>
        public string? Version { get; init; }
    }
}
