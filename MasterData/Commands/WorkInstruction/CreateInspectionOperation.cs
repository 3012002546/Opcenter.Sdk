namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates an Inspection Operation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateInspectionOperation
    : AppCommandBase<CreateInspectionOperation, CreateInspectionOperation.Request, CreateInspectionOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateInspectionOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateInspectionOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// Natural identifier of the Inspection Operation. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// Revision of the Inspection Operation. Maximum length: 255
        /// </param>
        public Request(string nId, string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
        }

        /// <summary>
        /// Natural identifier of the Inspection Operation. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Revision of the Inspection Operation. Maximum length: 255
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// Name of the Inspection Operation. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Inspection Operation. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateInspectionOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Inspection Operation.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
