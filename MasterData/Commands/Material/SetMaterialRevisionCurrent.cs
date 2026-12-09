namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Sets a Material Revision to Current.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialRevisionCurrent
    : AppCommandBase<SetMaterialRevisionCurrent, SetMaterialRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialRevisionCurrent.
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
