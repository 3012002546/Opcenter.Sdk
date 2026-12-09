namespace Opcenter.Sdk.MasterData.Commands.Sampling;

/// <summary>
/// Copies a Sample Definition (Characteristic Representation) Revision. A Sample Definition is internally
/// managed as a Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class CopyQualityExecutionCharacteristicRepresentation
    : AppCommandBase<CopyQualityExecutionCharacteristicRepresentation, CopyQualityExecutionCharacteristicRepresentation.Request, CopyQualityExecutionCharacteristicRepresentation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyQualityExecutionCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyQualityExecutionCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceNId">
        /// The natural identifier of the source Characteristic Representation. Maximum length: 255
        /// </param>
        /// <param name="sourceRevision">
        /// The Revision of the source Characteristic Representation. Maximum length: 255
        /// </param>
        /// <param name="targetNId">
        /// The natural identifier of the target Characteristic Representation. Maximum length: 255
        /// </param>
        /// <param name="targetRevision">
        /// The Revision of the target Characteristic Representation. Maximum length: 255
        /// </param>
        public Request(string sourceNId, string sourceRevision, string targetNId, string targetRevision)
        {
            ArgumentNullException.ThrowIfNull(sourceNId);
            ArgumentNullException.ThrowIfNull(sourceRevision);
            ArgumentNullException.ThrowIfNull(targetNId);
            ArgumentNullException.ThrowIfNull(targetRevision);

            SourceNId = sourceNId;
            SourceRevision = sourceRevision;
            TargetNId = targetNId;
            TargetRevision = targetRevision;
        }

        /// <summary>
        /// The natural identifier of the source Characteristic Representation. Maximum length: 255
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// The Revision of the source Characteristic Representation. Maximum length: 255
        /// </summary>
        public string SourceRevision { get; }

        /// <summary>
        /// The natural identifier of the target Characteristic Representation. Maximum length: 255
        /// </summary>
        public string TargetNId { get; }

        /// <summary>
        /// The Revision of the target Characteristic Representation. Maximum length: 255
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CopyQualityExecutionCharacteristicRepresentation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the copied Characteristic Representation.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
