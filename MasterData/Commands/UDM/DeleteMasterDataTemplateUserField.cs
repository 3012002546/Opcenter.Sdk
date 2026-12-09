namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Deletes an existing Master Data Template User Field. In the runtime user interface the User Field is named
/// Property.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class DeleteMasterDataTemplateUserField
    : AppCommandBase<DeleteMasterDataTemplateUserField, DeleteMasterDataTemplateUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMasterDataTemplateUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMasterDataTemplateUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Master Data Template User Field to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Master Data Template User Field to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
