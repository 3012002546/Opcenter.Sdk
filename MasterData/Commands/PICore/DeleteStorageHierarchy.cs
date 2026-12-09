namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Deletes the specified Storage Hierarchy.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteStorageHierarchy
    : AppCommandBase<DeleteStorageHierarchy, DeleteStorageHierarchy.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteStorageHierarchy(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteStorageHierarchy.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary identifier of the Storage Hierarchy to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary identifier of the Storage Hierarchy to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
