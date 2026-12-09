namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Creates a new Failure.
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class CreateFailure
    : AppCommandBase<CreateFailure, CreateFailure.Request, CreateFailure.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateFailure(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateFailure.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Failure Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// Revision of Failure Maximum length: 128.
        /// </param>
        public Request(string nId, string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
        }

        /// <summary>
        /// The natural key identifier of the Failure Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Failure Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Failure Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Primary key identifier of the Parent failure
        /// </summary>
        public Guid? ParentId { get; init; }

        /// <summary>
        /// Revision of Failure Maximum length: 128.
        /// </summary>
        public string Revision { get; }
    }

    /// <summary>
    /// The result returned by CreateFailure.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Failure
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? ParentId { get; init; }
    }
}
