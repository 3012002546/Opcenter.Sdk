namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Unsets a Material Tracking Unit Template as default.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UnsetMaterialTrackingUnitTemplateAsDefault
    : AppCommandBase<UnsetMaterialTrackingUnitTemplateAsDefault, UnsetMaterialTrackingUnitTemplateAsDefault.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetMaterialTrackingUnitTemplateAsDefault(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetMaterialTrackingUnitTemplateAsDefault.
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
