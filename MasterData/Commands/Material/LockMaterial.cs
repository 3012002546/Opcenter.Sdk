namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Locks a Material.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class LockMaterial
    : AppCommandBase<LockMaterial, LockMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LockMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LockMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material to be locked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material to be locked.
        /// </summary>
        public Guid Id { get; }
    }
}
