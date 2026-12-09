namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Removes the setting as Current from a Material revision.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UnsetMaterialRevisionCurrent
    : AppCommandBase<UnsetMaterialRevisionCurrent, UnsetMaterialRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetMaterialRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetMaterialRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material.
        /// </summary>
        public Guid Id { get; }
    }
}
