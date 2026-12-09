namespace Opcenter.Sdk.OperationalData.Commands.Quality;

/// <summary>
/// Creates the sample result in Opcenter EX PR database by fetching the result parameter values from Opcenter
/// Laboratory, for the sample created by Quality Task.
/// </summary>
[OpcenterApp(OpcenterApps.Quality)]
public sealed class CreateRDnLSampleResult
    : AppCommandBase<CreateRDnLSampleResult, CreateRDnLSampleResult.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateRDnLSampleResult(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateRDnLSampleResult.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sampleNId">
        /// The identifier of the Sample for which Result is being fetched. Maximum length: 255
        /// </param>
        public Request(string sampleNId)
        {
            ArgumentNullException.ThrowIfNull(sampleNId);

            SampleNId = sampleNId;
        }

        /// <summary>
        /// The identifier of the Sample for which Result is being fetched. Maximum length: 255
        /// </summary>
        public string SampleNId { get; }
    }
}
