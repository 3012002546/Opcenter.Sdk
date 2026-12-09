namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Deletes an Operation Equipment Specification instance.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteOperationEquipmentSpecification
    : AppCommandBase<DeleteOperationEquipmentSpecification, DeleteOperationEquipmentSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteOperationEquipmentSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteOperationEquipmentSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Operation Equipment Specification instance that must be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Operation Equipment Specification instance that must be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
