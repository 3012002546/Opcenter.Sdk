namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Configures the Material Tracking Unit Template to read-only by setting the attribute IsFrozen to True.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class FreezeMaterialTrackingUnitTemplate
    : AppCommandBase<FreezeMaterialTrackingUnitTemplate, FreezeMaterialTrackingUnitTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeMaterialTrackingUnitTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeMaterialTrackingUnitTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Template.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Template.
        /// </summary>
        public Guid Id { get; }
    }
}
