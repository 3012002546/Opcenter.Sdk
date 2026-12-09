namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets the material of a Material Tracking Unit Aggregate.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialTrackingUnitAggregateMaterial
    : AppCommandBase<SetMaterialTrackingUnitAggregateMaterial, SetMaterialTrackingUnitAggregateMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialTrackingUnitAggregateMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialTrackingUnitAggregateMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the Material making up the Material Tracking Unit Aggregate. Maximum
        /// length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material making up the Material Tracking Unit Aggregate (if null = Current).
        /// Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The unique identifier of the Material making up the Material Tracking Unit Aggregate. Maximum
        /// length: 384
        /// </summary>
        public string? MaterialUId { get; init; }
    }
}
