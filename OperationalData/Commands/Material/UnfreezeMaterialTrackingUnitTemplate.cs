namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Removes the read-only setting from the Material Tracking Unit Template by setting the attribute IsFrozen
/// to False.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UnfreezeMaterialTrackingUnitTemplate
    : AppCommandBase<UnfreezeMaterialTrackingUnitTemplate, UnfreezeMaterialTrackingUnitTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeMaterialTrackingUnitTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeMaterialTrackingUnitTemplate.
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
