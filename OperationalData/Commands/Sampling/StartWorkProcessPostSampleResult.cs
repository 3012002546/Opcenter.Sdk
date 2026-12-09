namespace Opcenter.Sdk.OperationalData.Commands.Sampling;

/// <summary>
/// Creates and runs a new Work Process when Sample Results are received in Opcenter EX PR environment.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class StartWorkProcessPostSampleResult
    : AppCommandBase<StartWorkProcessPostSampleResult, StartWorkProcessPostSampleResult.Request, StartWorkProcessPostSampleResult.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public StartWorkProcessPostSampleResult(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for StartWorkProcessPostSampleResult.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sampleNId">
        /// The natural identifier of the Sample for which Sample Results are received. Maximum length: 255
        /// </param>
        public Request(string sampleNId)
        {
            ArgumentNullException.ThrowIfNull(sampleNId);

            SampleNId = sampleNId;
        }

        /// <summary>
        /// The natural identifier of the Sample for which Sample Results are received. Maximum length: 255
        /// </summary>
        public string SampleNId { get; }
    }

    /// <summary>
    /// The result returned by StartWorkProcessPostSampleResult.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The natural identifier of the Work Process to be started when Sample Results are received. Maximum
        /// length: 255
        /// </summary>
        public string? WorkProcessNId { get; init; }
    }
}
