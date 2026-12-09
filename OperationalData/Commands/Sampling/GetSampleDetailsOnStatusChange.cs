namespace Opcenter.Sdk.OperationalData.Commands.Sampling;

/// <summary>
/// Returns Attributes and EventDetails information on status change in Opcenter Laboratory. The command
/// performs the following check and returns the error code if the check does not pass: 12084: checks if
/// system can create Sample Result as Opcenter Laboratory could not provide the Sample Id.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class GetSampleDetailsOnStatusChange
    : AppCommandBase<GetSampleDetailsOnStatusChange, GetSampleDetailsOnStatusChange.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public GetSampleDetailsOnStatusChange(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for GetSampleDetailsOnStatusChange.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The information such as Attributes and EventDetails to be passed in JSON format, on status change.
        /// Maximum length: Max
        /// </summary>
        public string? StatusChangeInfo { get; init; }
    }
}
