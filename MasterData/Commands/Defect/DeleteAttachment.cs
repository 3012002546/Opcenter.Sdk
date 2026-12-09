namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Delete attachment removing the file
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class DeleteAttachment
    : AppCommandBase<DeleteAttachment, DeleteAttachment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteAttachment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteAttachment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The primary key identifier of the attachment to be deleted. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The primary key identifier of the attachment to be deleted. Maximum length: 255
        /// </summary>
        public string NId { get; }
    }
}
