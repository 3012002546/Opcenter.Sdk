namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Updates one or more properties of a Material Tracking Unit Aggregate.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UpdateMaterialTrackingUnitAggregate
    : AppCommandBase<UpdateMaterialTrackingUnitAggregate, UpdateMaterialTrackingUnitAggregate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateMaterialTrackingUnitAggregate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateMaterialTrackingUnitAggregate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Aggregate to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Material Tracking Unit Aggregate. Use the special character "\u0091" to
        /// specify the identifier for the Numbering Pattern eg. "\u0091MyPatternName". Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Tracking Unit Aggregate. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// CodeType of Material Tracking Unit Aggregate (allowed values are BatchId, SerialNumber)
        /// </summary>
        public global::Opcenter.Sdk.OperationalData.Entitys.Types.MAT_OP.Contracts.MTUCodeType? CodeType { get; init; }

        /// <summary>
        /// BatchId or SerialNumber of Material Tracking Unit Aggregate Maximum length: 255
        /// </summary>
        public string? Code { get; init; }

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
        /// The quantity of the Material Tracking Unit Aggregate.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The natural key identifier of the State Machined to which the Status of the Material Tracking Unit
        /// Aggregate belongs. Maximum length: 255
        /// </summary>
        public string? StateMachineNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Status related to the Material Tracking Unit Aggregate. Maximum
        /// length: 255
        /// </summary>
        public string? StatusNId { get; init; }

        /// <summary>
        /// The natural key identifier of the related Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentNId { get; init; }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate.
        /// </summary>
        public Guid? MaterialTrackingUnitAggregateId { get; init; }
    }
}
