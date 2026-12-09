namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Exports a list of Signal Rules.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class ExportSignalRules
    : AppCommandBase<ExportSignalRules, ExportSignalRules.Request, ExportSignalRules.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ExportSignalRules(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ExportSignalRules.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The list of primary key identifiers of the Signal Rule to be exported.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by ExportSignalRules.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the exported Signal Rule.
        /// </summary>
        public List<Guid>? ExportedSignalRuleIds { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the not exported Signal Rule.
        /// </summary>
        public List<Guid>? NotExportedSignalRuleIds { get; init; }

        /// <summary>
        /// The exported Signal Rules in json format. Maximum length: Max
        /// </summary>
        public string? JsonResult { get; init; }
    }
}
