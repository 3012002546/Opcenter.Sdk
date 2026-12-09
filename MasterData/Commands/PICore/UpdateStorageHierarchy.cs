namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Updates the name and/or the description of a Storage Hierarchy.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateStorageHierarchy
    : AppCommandBase<UpdateStorageHierarchy, UpdateStorageHierarchy.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateStorageHierarchy(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateStorageHierarchy.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary identifier of the Storage Hierarchy to be modified.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary identifier of the Storage Hierarchy to be modified.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new name assigned to the Storage Hierarchy. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// New additional information on the Storage Hierarchy. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }
}
