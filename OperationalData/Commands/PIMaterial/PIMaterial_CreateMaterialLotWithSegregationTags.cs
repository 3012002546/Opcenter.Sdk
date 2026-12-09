namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Creates and/or updates a Material Lot and, if required, it creates and/or update the relative MTU in UAPI
/// environment. Furthermore it allows to assign a list of segregation tags to the Material Lot and/or MTU.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_CreateMaterialLotWithSegregationTags
    : AppCommandBase<PIMaterial_CreateMaterialLotWithSegregationTags, PIMaterial_CreateMaterialLotWithSegregationTags.Request, PIMaterial_CreateMaterialLotWithSegregationTags.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_CreateMaterialLotWithSegregationTags(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_CreateMaterialLotWithSegregationTags.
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
        /// The quantity of the Material Lot.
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

        /// <summary>
        /// For future use. Maximum length: 255
        /// </summary>
        public string? MaterialUId { get; init; }

        /// <summary>
        /// BatchId or SerialNumber of Material Tracking Unit Maximum length: 255
        /// </summary>
        public string? Code { get; init; }

        /// <summary>
        /// CodeType of Material Tracking Unit (allowed values are BatchId, SerialNumber) Maximum length: 255
        /// </summary>
        public string? CodeType { get; init; }

        /// <summary>
        /// The natural key identifier of the Material Tracking Unit Template used to create the Material
        /// Tracking Unit. Maximum length: 255
        /// </summary>
        public string? MTUTemplateNId { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine used to create the MTU. Maximum length: 255
        /// </summary>
        public string? MTUStateMachineNId { get; init; }

        /// <summary>
        /// Additional information on the MaterialLot. This property is not used by the command and it is
        /// meant for integration purpose. In case a post action is implemented on this command, this
        /// additional information is passed in input to the post action. Maximum length: Max
        /// </summary>
        public string? Bag { get; init; }

        /// <summary>
        /// The natural key identifier of the Status related to the Material Lot. Maximum length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// The list of the Names of the Segregation Tags to be assigned to the Material Lot.
        /// </summary>
        public List<string>? SegregationTags { get; init; }

        /// <summary>
        /// TRUE if the MTU must be creates and/or updates. FALSE otherwise
        /// </summary>
        public bool? MTUAutomaticCreation { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment where the Material Tracking Unit is located. Maximum
        /// length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }
    }

    /// <summary>
    /// The result returned by PIMaterial_CreateMaterialLotWithSegregationTags.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Material Lot created.
        /// </summary>
        public Guid? MaterialLotId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? MaterialTrackingUnitId { get; init; }
    }
}
