namespace Opcenter.Sdk.OperationalData.Commands.Sampling;

/// <summary>
/// Fetches the configuration details required for integration with Opcenter Laboratory. The command performs
/// the following checks and returns the respective error code if the check does not pass: 12085: checks if
/// every Configuration Key required for establishing the connection is configured. 12086: checks if the
/// configured Password is correct. 12087: checks if the support for securing application data is enabled in
/// User Management Console. 12088: checks if value(s) for Configuration Key(s) is configured. 12089: checks
/// if specified format of URLs is correct.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class GetRDnLConfigurationData
    : AppCommandBase<GetRDnLConfigurationData, GetRDnLConfigurationData.Request, GetRDnLConfigurationData.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetRDnLConfigurationData(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetRDnLConfigurationData.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="isServiceLayerCall">
        /// (For internal use) A flag to differentiate the instances of command execution. Such as, when the
        /// command is executed for loading a SWAC component, the flag will be True. For any other instance of
        /// command execution, the flag will be False. When calling this command from Service Layer, you must
        /// always set the flag to True, to avoid security breach. For example, the value configured in
        /// Password field can get exposed if you keep the flag as False when executing the command from
        /// Service Layer.
        /// </param>
        public Request(bool isServiceLayerCall)
        {
            IsServiceLayerCall = isServiceLayerCall;
        }

        /// <summary>
        /// (For internal use) A flag to differentiate the instances of command execution. Such as, when the
        /// command is executed for loading a SWAC component, the flag will be True. For any other instance of
        /// command execution, the flag will be False. When calling this command from Service Layer, you must
        /// always set the flag to True, to avoid security breach. For example, the value configured in
        /// Password field can get exposed if you keep the flag as False when executing the command from
        /// Service Layer.
        /// </summary>
        public bool IsServiceLayerCall { get; }
    }

    /// <summary>
    /// The result returned by GetRDnLConfigurationData.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The base URL of SWAC configuration. Maximum length: 255
        /// </summary>
        public string? RDnLSwacConfigBaseUrl { get; init; }

        /// <summary>
        /// The base URL of SWAC. Maximum length: 255
        /// </summary>
        public string? RDnLSwacBaseUrl { get; init; }

        /// <summary>
        /// The base URL of the GIL. Maximum length: 255
        /// </summary>
        public string? GILBaseURL { get; init; }

        /// <summary>
        /// The database connection string name. Maximum length: 255
        /// </summary>
        public string? RDnLDatabase { get; init; }

        /// <summary>
        /// The culture code of the Data Language to be used when interacting with the GIL. Maximum length:
        /// 255
        /// </summary>
        public string? RDnLLanguage { get; init; }

        /// <summary>
        /// The domain and username of the account used for the integration. Maximum length: 255
        /// </summary>
        public string? RDnLUsername { get; init; }

        /// <summary>
        /// The password of the account used for the integration. Maximum length: 255
        /// </summary>
        public string? RDnLPassword { get; init; }

        /// <summary>
        /// The value to be set for Parameter Group creation in Opcenter Laboratory. Maximum length: 255
        /// </summary>
        public string? RDnLParameterGroupCreation { get; init; }
    }
}
