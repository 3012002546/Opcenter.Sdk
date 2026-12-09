namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Updates the status of Sample in the Opcenter EXPR database everytime it is updated in the LIMS.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class UpdateSampleStatus
    : AppCommandBase<UpdateSampleStatus, UpdateSampleStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSampleStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSampleStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sampleNId">
        /// The natural identifier of the Sample. Maximum length: 512
        /// </param>
        /// <param name="status">
        /// The current status of Sample received from the LIMS. Maximum length: 512
        /// </param>
        public Request(string sampleNId, string status)
        {
            ArgumentNullException.ThrowIfNull(sampleNId);
            ArgumentNullException.ThrowIfNull(status);

            SampleNId = sampleNId;
            Status = status;
        }

        /// <summary>
        /// The natural identifier of the Sample. Maximum length: 512
        /// </summary>
        public string SampleNId { get; }

        /// <summary>
        /// The current status of Sample received from the LIMS. Maximum length: 512
        /// </summary>
        public string Status { get; }
    }
}
