namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Unlocks a Material.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UnlockMaterial
    : AppCommandBase<UnlockMaterial, UnlockMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnlockMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnlockMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material to be unlocked.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material to be unlocked.
        /// </summary>
        public Guid Id { get; }
    }
}
