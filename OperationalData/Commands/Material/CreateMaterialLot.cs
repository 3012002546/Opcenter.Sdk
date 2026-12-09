namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Creates a Material Lot.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CreateMaterialLot
    : AppCommandBase<CreateMaterialLot, CreateMaterialLot.Request, CreateMaterialLot.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialLot(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialLot.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Material Lot. Use the special character "\u0091" to specify the
        /// identifier for the Numbering Pattern eg. "\u0091MyPatternNId". Maximum length: 255
        /// </param>
        /// <param name="materialNId">
        /// The natural key identifier of the Material related to the Material Lot. Maximum length: 255
        /// </param>
        public Request(string nId, string materialNId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(materialNId);

            NId = nId;
            MaterialNId = materialNId;
        }

        /// <summary>
        /// The natural key identifier of the Material Lot. Use the special character "\u0091" to specify the
        /// identifier for the Numbering Pattern eg. "\u0091MyPatternNId". Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Material Lot. Use the special character "\u0091" to specify the
        /// identifier for the Numbering Pattern eg. "\u0091MyPatternName". Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Lot. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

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
        /// The natural key identifier of the Material Lot Template used to create the Material Lot. Maximum
        /// length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine used to create the Material Lot. Maximum length:
        /// 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// Indicates if use the default Material Lot Template or not to use a template.
        /// </summary>
        public bool? UseDefault { get; init; }

        /// <summary>
        /// The quantity of the Material Lot. You must either specify both the QuantityValue and the related
        /// UoMNId or leave both properties empty.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The list of Properties to add.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? Properties { get; init; }

        /// <summary>
        /// Indicates if use the Current Material or not.
        /// </summary>
        public bool? UseCurrentRevision { get; init; }
    }

    /// <summary>
    /// The result returned by CreateMaterialLot.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Material Lot created.
        /// </summary>
        public Guid? MaterialLotId { get; init; }
    }
}
