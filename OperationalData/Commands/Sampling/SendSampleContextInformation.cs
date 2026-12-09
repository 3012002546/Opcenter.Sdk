namespace Opcenter.Sdk.OperationalData.Commands.Sampling;

/// <summary>
/// Sends the context information for a Sample to Opcenter Laboratory.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class SendSampleContextInformation
    : AppCommandBase<SendSampleContextInformation, SendSampleContextInformation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SendSampleContextInformation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SendSampleContextInformation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sampleNId">
        /// - Maximum length: 255
        /// </param>
        public Request(string sampleNId)
        {
            ArgumentNullException.ThrowIfNull(sampleNId);

            SampleNId = sampleNId;
        }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string SampleNId { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? TaskNId { get; init; }
    }
}
