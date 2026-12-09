namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates a new revision of the Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateCharacteristicRepresentationRevision
    : AppCommandBase<CreateCharacteristicRepresentationRevision, CreateCharacteristicRepresentationRevision.Request, CreateCharacteristicRepresentationRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateCharacteristicRepresentationRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateCharacteristicRepresentationRevision.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="chrReprId">
        /// Identifier of the Characteristic Representation.
        /// </param>
        /// <param name="targetRevision">
        /// The new Revision to be created of Characteristic Representation. Maximum length: 255
        /// </param>
        public Request(Guid chrReprId, string targetRevision)
        {
            ArgumentNullException.ThrowIfNull(targetRevision);

            ChrReprId = chrReprId;
            TargetRevision = targetRevision;
        }

        /// <summary>
        /// Identifier of the Characteristic Representation.
        /// </summary>
        public Guid ChrReprId { get; }

        /// <summary>
        /// The new Revision to be created of Characteristic Representation. Maximum length: 255
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CreateCharacteristicRepresentationRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the revised Characteristic Representation.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
