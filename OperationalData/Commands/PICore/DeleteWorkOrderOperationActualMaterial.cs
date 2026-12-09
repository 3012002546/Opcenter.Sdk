namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Removes the association between the Work Order Operation and the Actual Material, given as input.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteWorkOrderOperationActualMaterial
    : AppCommandBase<DeleteWorkOrderOperationActualMaterial, DeleteWorkOrderOperationActualMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkOrderOperationActualMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkOrderOperationActualMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Actual Material.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Actual Material.
        /// </summary>
        public Guid Id { get; }
    }
}
