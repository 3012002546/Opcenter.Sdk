namespace Opcenter.Sdk.OperationalData.Commands.QualityConfiguration;

/// <summary>
/// Checks whether connection with Opcenter Laboratory is successful. The command performs the following
/// checks and returns the respective error code if the check does not pass: 12085: checks if every
/// Configuration Key required for establishing the connection is configured. 12086: checks if the configured
/// Password is correct. 12087: checks if the support for securing application data is enabled in User
/// Management Console. 12088: checks if value(s) for Configuration Key(s) is configured. 12089: checks if
/// specified format of URLs is correct. 12099: checks if Server could understand the Request. 12100: checks
/// if configured user is authorized. 12101: checks if URL specified for Generic Integration Layer is correct.
/// 12102: checks if there was a Request Timeout. 12103: checks if the Service is unavailable. 12104: checks
/// if configuration details are correct.
/// </summary>
[OpcenterApp(OpcenterApps.QualityConfiguration)]
public sealed class QualityConfiguration_CheckRDnLConnection
    : AppCommandBase<QualityConfiguration_CheckRDnLConnection, QualityConfiguration_CheckRDnLConnection.Request, QualityConfiguration_CheckRDnLConnection.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public QualityConfiguration_CheckRDnLConnection(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for QualityConfiguration_CheckRDnLConnection.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by QualityConfiguration_CheckRDnLConnection.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// A message regarding status of connection with Opcenter Laboratory, such as connection failure or
        /// success. Maximum length: 255
        /// </summary>
        public string? Message { get; init; }
    }
}
