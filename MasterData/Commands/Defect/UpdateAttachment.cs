namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Update attachment
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class UpdateAttachment
    : AppCommandBase<UpdateAttachment, UpdateAttachment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateAttachment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateAttachment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Attachment to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Attachment to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Attachment Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Attachment Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }
}
