namespace Opcenter.Sdk.MasterData.Commands.Signals;

/// <summary>
/// Retrieves the list of available time zones.
/// </summary>
[OpcenterApp(OpcenterApps.Signals)]
public sealed class GetTimeZones
    : AppCommandBase<GetTimeZones, GetTimeZones.Request, GetTimeZones.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetTimeZones(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetTimeZones.
    /// </summary>
    public sealed class Request
    {
    }

    /// <summary>
    /// The result returned by GetTimeZones.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of available Time Zones Maximum length: 65535
        /// </summary>
        public string? TimeZoneList { get; init; }
    }
}
