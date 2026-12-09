namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Deletes an Actual Equipment (of a Work Order Operation). This command checks if the given Actual Equipment
/// exists. Otherwise it throws the error 11313.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteWorkOrderOperationActualEquipment
    : AppCommandBase<DeleteWorkOrderOperationActualEquipment, DeleteWorkOrderOperationActualEquipment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkOrderOperationActualEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkOrderOperationActualEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Actual Equipment to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Actual Equipment to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
