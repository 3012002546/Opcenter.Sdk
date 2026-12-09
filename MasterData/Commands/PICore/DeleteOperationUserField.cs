namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Deletes an existing Operation User Field.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteOperationUserField
    : AppCommandBase<DeleteOperationUserField, DeleteOperationUserField.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteOperationUserField(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteOperationUserField.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Operation User Field to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Operation User Field to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
