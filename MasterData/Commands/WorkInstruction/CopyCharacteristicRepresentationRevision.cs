namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Copies a Characteristic Represetntation Revision.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CopyCharacteristicRepresentationRevision
    : AppCommandBase<CopyCharacteristicRepresentationRevision, CopyCharacteristicRepresentationRevision.Request, CopyCharacteristicRepresentationRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyCharacteristicRepresentationRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyCharacteristicRepresentationRevision.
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
    /// The result returned by CopyCharacteristicRepresentationRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Identifier of the copied Characteristic Representation
        /// </summary>
        public Guid? Id { get; init; }
    }
}
