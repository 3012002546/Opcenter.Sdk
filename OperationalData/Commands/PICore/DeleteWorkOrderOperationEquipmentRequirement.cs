namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Deletes a Work Order Operation Equipment Requirement.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteWorkOrderOperationEquipmentRequirement
    : AppCommandBase<DeleteWorkOrderOperationEquipmentRequirement, DeleteWorkOrderOperationEquipmentRequirement.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkOrderOperationEquipmentRequirement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkOrderOperationEquipmentRequirement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Order Operation Equipment Requirement that must be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Order Operation Equipment Requirement that must be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
