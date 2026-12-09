namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Removes the read-only setting from a Material Tracking Unit by setting the attribute IsFrozen to False.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UnfreezeMaterialTrackingUnit
    : AppCommandBase<UnfreezeMaterialTrackingUnit, UnfreezeMaterialTrackingUnit.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeMaterialTrackingUnit(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeMaterialTrackingUnit.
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
