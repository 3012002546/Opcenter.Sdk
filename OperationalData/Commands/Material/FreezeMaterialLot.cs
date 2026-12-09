namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Configures the Material Lot to read-only by setting the attribute IsFrozen to True.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class FreezeMaterialLot
    : AppCommandBase<FreezeMaterialLot, FreezeMaterialLot.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeMaterialLot(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeMaterialLot.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Lot.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot.
        /// </summary>
        public Guid Id { get; }
    }
}
