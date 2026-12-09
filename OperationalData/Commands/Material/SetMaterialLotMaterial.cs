namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Sets a new Material to a Material Lot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class SetMaterialLotMaterial
    : AppCommandBase<SetMaterialLotMaterial, SetMaterialLotMaterial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetMaterialLotMaterial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetMaterialLotMaterial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Lot.
        /// </param>
        /// <param name="materialNId">
        /// The natural key identifier of the Material related to the Material Lot. Maximum length: 255
        /// </param>
        /// <param name="useCurrentRevision">
        /// Indicates if use the Current Material or not.
        /// </param>
        public Request(Guid id, string materialNId, bool useCurrentRevision)
        {
            ArgumentNullException.ThrowIfNull(materialNId);

            Id = id;
            MaterialNId = materialNId;
            UseCurrentRevision = useCurrentRevision;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the Material related to the Material Lot. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The revision of the Material related to the Material Lot. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The unique identifier of the Material related to the Material Lot. Maximum length: 384
        /// </summary>
        public string? MaterialUId { get; init; }

        /// <summary>
        /// The Opcenter UseCurrentRevisionFlag0 input field.
        /// </summary>
        public bool? UseCurrentRevisionFlag0 { get; init; }

        /// <summary>
        /// Indicates if use the Current Material or not.
        /// </summary>
        public bool UseCurrentRevision { get; }
    }
}
