namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Retrieves the current time zone of the server along with the list of available time zones.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class GetTimeZoneInformation
    : AppCommandBase<GetTimeZoneInformation, GetTimeZoneInformation.Request, GetTimeZoneInformation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetTimeZoneInformation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetTimeZoneInformation.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by GetTimeZoneInformation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of available timezones along with the current time zone. Maximum length: 65535
        /// </summary>
        public string? TimeZonesList { get; init; }
    }
}
