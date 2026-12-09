namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Deletes an existing Material Lot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class DeleteMaterialLot
    : AppCommandBase<DeleteMaterialLot, DeleteMaterialLot.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteMaterialLot(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteMaterialLot.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Lot to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
