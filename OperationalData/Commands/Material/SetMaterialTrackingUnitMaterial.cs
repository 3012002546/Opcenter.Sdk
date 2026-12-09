namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets the material property of a Material Tracking Unit Aggregate, checking if it is compatible with the
/// Unit of Measure and the Material Lot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialTrackingUnitMaterial
    : AppCommandBase<SetMaterialTrackingUnitMaterial, SetMaterialTrackingUnitMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialTrackingUnitMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialTrackingUnitMaterial.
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

        /// <summary>
        /// The natural key identifier of the Material making up the Material Tracking Unit. Maximum length:
        /// 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material making up the Material Tracking Unit (if null = Current). Maximum
        /// length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The unique identifier of the Material making up the Material Tracking Unit. Maximum length: 384
        /// </summary>
        public string? MaterialUId { get; init; }
    }
}
