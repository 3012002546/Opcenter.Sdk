namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Unsets a Material Tracking Unit Aggregate Template as default.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UnsetMaterialTrackingUnitAggregateTemplateAsDefault
    : AppCommandBase<UnsetMaterialTrackingUnitAggregateTemplateAsDefault, UnsetMaterialTrackingUnitAggregateTemplateAsDefault.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetMaterialTrackingUnitAggregateTemplateAsDefault(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetMaterialTrackingUnitAggregateTemplateAsDefault.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Aggregate Template.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate Template.
        /// </summary>
        public Guid Id { get; }
    }
}
