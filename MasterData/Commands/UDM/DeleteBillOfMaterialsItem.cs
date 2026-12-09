namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Deletes an existing Bill of Materials Item.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class DeleteBillOfMaterialsItem
    : AppCommandBase<DeleteBillOfMaterialsItem, DeleteBillOfMaterialsItem.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteBillOfMaterialsItem(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteBillOfMaterialsItem.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials Item to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials Item to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
