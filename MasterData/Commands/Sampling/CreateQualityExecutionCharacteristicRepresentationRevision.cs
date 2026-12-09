namespace Opcenter.Sdk.MasterData.Commands.Sampling;

/// <summary>
/// Creates a new revision of the Sample Definition (Characteristic Representation). A Sample Definition is
/// internally managed as a Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class CreateQualityExecutionCharacteristicRepresentationRevision
    : AppCommandBase<CreateQualityExecutionCharacteristicRepresentationRevision, CreateQualityExecutionCharacteristicRepresentationRevision.Request, CreateQualityExecutionCharacteristicRepresentationRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateQualityExecutionCharacteristicRepresentationRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateQualityExecutionCharacteristicRepresentationRevision.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Characteristic Representation.
        /// </param>
        /// <param name="targetRevision">
        /// The new Revision to be created of Characteristic Representation. Maximum length: 255
        /// </param>
        public Request(Guid id, string targetRevision)
        {
            ArgumentNullException.ThrowIfNull(targetRevision);

            Id = id;
            TargetRevision = targetRevision;
        }

        /// <summary>
        /// The identifier of the Characteristic Representation.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new Revision to be created of Characteristic Representation. Maximum length: 255
        /// </summary>
        public string TargetRevision { get; }
    }

    /// <summary>
    /// The result returned by CreateQualityExecutionCharacteristicRepresentationRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? Id { get; init; }
    }
}
