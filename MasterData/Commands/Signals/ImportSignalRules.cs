namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Imports a list of Signal Rules from a json structure.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class ImportSignalRules
    : AppCommandBase<ImportSignalRules, ImportSignalRules.Request, ImportSignalRules.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ImportSignalRules(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ImportSignalRules.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="jsonInput">
        /// The Signal Rules to import in json format. Maximum length: Max
        /// </param>
        /// <param name="overwriteExistingRules">
        /// Indicates if existing rules have to be ovewritten or discarded.
        /// </param>
        public Request(string jsonInput, bool overwriteExistingRules)
        {
            ArgumentNullException.ThrowIfNull(jsonInput);

            JsonInput = jsonInput;
            OverwriteExistingRules = overwriteExistingRules;
        }

        /// <summary>
        /// The Signal Rules to import in json format. Maximum length: Max
        /// </summary>
        public string JsonInput { get; }

        /// <summary>
        /// Indicates if existing rules have to be ovewritten or discarded.
        /// </summary>
        public bool OverwriteExistingRules { get; }
    }

    /// <summary>
    /// The result returned by ImportSignalRules.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the created Signal Rule.
        /// </summary>
        public List<Guid>? CreatedSignalRuleIds { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the updated Signal Rule.
        /// </summary>
        public List<Guid>? UpdatedSignalRuleIds { get; init; }
    }
}
