namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Removes the association of a Material from an existing BillOfMaterial Extended Entity.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteBillOfMaterialsExtended
    : AppCommandBase<DeleteBillOfMaterialsExtended, DeleteBillOfMaterialsExtended.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteBillOfMaterialsExtended(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteBillOfMaterialsExtended.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="boMId">
        /// The primary key identifier of the Bill of Materials to be deleted.
        /// </param>
        public Request(Guid boMId)
        {
            BoMId = boMId;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials to be deleted.
        /// </summary>
        public Guid BoMId { get; }
    }
}
