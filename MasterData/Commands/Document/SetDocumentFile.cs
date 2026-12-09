namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Sets a new File to the Document.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class SetDocumentFile
    : AppCommandBase<SetDocumentFile, SetDocumentFile.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetDocumentFile(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetDocumentFile.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Document to be deleted.
        /// </param>
        /// <param name="newFile">
        /// -
        /// </param>
        public Request(Guid id, global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType newFile)
        {
            ArgumentNullException.ThrowIfNull(newFile);

            Id = id;
            NewFile = newFile;
        }

        /// <summary>
        /// The primary key identifier of the Document to be deleted.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// -
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.FileType NewFile { get; }
    }
}
