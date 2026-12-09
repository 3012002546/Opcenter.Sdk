namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Deletes an existing Runtime Characteristic Representation container.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DeleteRuntimeChrReprContainer
    : AppCommandBase<DeleteRuntimeChrReprContainer, DeleteRuntimeChrReprContainer.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteRuntimeChrReprContainer(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteRuntimeChrReprContainer.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Runtime Characteristic Representation container to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Runtime Characteristic Representation container to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
