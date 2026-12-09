namespace Opcenter.Sdk.OperationalData.Commands.Sampling;

/// <summary>
/// Updates the version of Sample in the Opcenter EX PR database with that is received from the Laboratory at
/// the time of receiving Sample Results.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class UpdateSampleVersion
    : AppCommandBase<UpdateSampleVersion, UpdateSampleVersion.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSampleVersion(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSampleVersion.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sampleNId">
        /// The natural identifier of the Sample. Maximum length: 512
        /// </param>
        /// <param name="version">
        /// The version of Sample maintained by the Laboratory at the time of sending Sample Results to
        /// Opcenter EXPR. Maximum length: 512
        /// </param>
        public Request(string sampleNId, string version)
        {
            ArgumentNullException.ThrowIfNull(sampleNId);
            ArgumentNullException.ThrowIfNull(version);

            SampleNId = sampleNId;
            Version = version;
        }

        /// <summary>
        /// The natural identifier of the Sample. Maximum length: 512
        /// </summary>
        public string SampleNId { get; }

        /// <summary>
        /// The version of Sample maintained by the Laboratory at the time of sending Sample Results to
        /// Opcenter EXPR. Maximum length: 512
        /// </summary>
        public string Version { get; }
    }
}
