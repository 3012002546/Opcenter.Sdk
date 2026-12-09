namespace Opcenter.Sdk.OperationalData.Commands.MaterialIssuing;

/// <summary>
/// Creates a Material Tracking Unit.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class CreateMaterialTrackingUnit
    : AppCommandBase<CreateMaterialTrackingUnit, CreateMaterialTrackingUnit.Request, CreateMaterialTrackingUnit.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateMaterialTrackingUnit(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateMaterialTrackingUnit.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the Material Tracking Unit. Use the special character "\u0091" to
        /// specify the identifier for the Numbering Pattern eg. "\u0091PatternNId". Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural identifier of the Material Tracking Unit. Use the special character "\u0091" to
        /// specify the identifier for the Numbering Pattern eg. "\u0091PatternNId". Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Material Tracking Unit. Use the special character "\u0091" to specify the
        /// identifier for the Numbering Pattern eg. "\u0091MyPatternName". Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Tracking Unit. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// CodeType of Material Tracking Unit (allowed values are BatchId, SerialNumber)
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.MAT_OP.Contracts.MTUCodeType? CodeType { get; init; }

        /// <summary>
        /// BatchId or SerialNumber of Material Tracking Unit Maximum length: 255
        /// </summary>
        public string? Code { get; init; }

        /// <summary>
        /// The natural key identifier of the Material Lot to which the Material Tracking Unit refers Maximum
        /// length: 255
        /// </summary>
        public string? MaterialLotNId { get; init; }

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

        /// <summary>
        /// The quantity of the Material that constitutes the Material Tracking Unit. You must either specify
        /// both the QuantityValue and the related UoMNId or leave both properties empty.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The natural key identifier of the Material Tracking Unit Template used to create the Material
        /// Tracking Unit. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machine used to create the Material Lot. Maximum length:
        /// 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// Indicates if use the default Material Tracking Unit Template or not to use a template.
        /// </summary>
        public bool? UseDefault { get; init; }

        /// <summary>
        /// The natural key identifier of the Equipment where the Material Tracking Unit is located. If you
        /// set this parameter, you cannot set MaterialTrackingUnitAggregateId. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate where the Material Tracking
        /// Unit is located. If you set this parameter, you cannot set EquipmentNId.
        /// </summary>
        public Guid? MaterialTrackingUnitAggregateId { get; init; }

        /// <summary>
        /// The properties of the Material Tracking Unit.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.PropertyParameterTypeCreate>? Properties { get; init; }
    }

    /// <summary>
    /// The result returned by CreateMaterialTrackingUnit.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Material Tracking Unit created.
        /// </summary>
        public Guid? MaterialTrackingUnitId { get; init; }
    }
}
