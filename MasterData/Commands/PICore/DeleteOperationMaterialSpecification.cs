namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Deletes an operation material specification.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteOperationMaterialSpecification
    : AppCommandBase<DeleteOperationMaterialSpecification, DeleteOperationMaterialSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteOperationMaterialSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteOperationMaterialSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Operation Material Specification that must be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the Operation Material Specification that must be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
