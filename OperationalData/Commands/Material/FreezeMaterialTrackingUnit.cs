namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Configures the Material Tracking Unit to read-only by setting the attribute IsFrozen to True.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class FreezeMaterialTrackingUnit
    : AppCommandBase<FreezeMaterialTrackingUnit, FreezeMaterialTrackingUnit.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeMaterialTrackingUnit(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeMaterialTrackingUnit.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit.
        /// </summary>
        public Guid Id { get; }
    }
}
