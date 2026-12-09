using Opcenter.Sdk.OperationalData.Entitys.Types.PITnT_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PIEquipment;

/// <summary>
/// Creates a Equipment Operation Tracking. The command checks:
/// </summary>
[OpcenterApp(OpcenterApps.PIEquipment)]
public sealed class PIEquipment_CreateEquipmentOperationTracking
    : AppCommandBase<PIEquipment_CreateEquipmentOperationTracking, PIEquipment_CreateEquipmentOperationTracking.Request, PIEquipment_CreateEquipmentOperationTracking.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIEquipment_CreateEquipmentOperationTracking(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIEquipment_CreateEquipmentOperationTracking.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentId">
        /// The primary identifier of the tracked Equipment.
        /// </param>
        /// <param name="equipmentNId">
        /// The natural key identifier of the tracked Equipment. Maximum length: 255
        /// </param>
        public Request(Guid equipmentId, string equipmentNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentNId);

            EquipmentId = equipmentId;
            EquipmentNId = equipmentNId;
        }

        /// <summary>
        /// The Opcenter EquipmentIdFlag0 input field.
        /// </summary>
        public bool? EquipmentIdFlag0 { get; init; }

        /// <summary>
        /// The primary identifier of the tracked Equipment.
        /// </summary>
        public Guid EquipmentId { get; }

        /// <summary>
        /// The natural key identifier of the tracked Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }

        /// <summary>
        /// The name assigned to the tracked Equipment. Maximum length: 255
        /// </summary>
        public string? EquipmentName { get; init; }

        /// <summary>
        /// The natural key identifier of the tracked Equipment State Machine. Maximum length: 255
        /// </summary>
        public string? EquipmentStateMachineNId { get; init; }

        /// <summary>
        /// The natural key identifier of the tracked Equipment Status. Maximum length: 255
        /// </summary>
        public string? EquipmentStatusNId { get; init; }

        /// <summary>
        /// Time (in UTC) when the operation was executed.
        /// </summary>
        public DateTimeOffset? Timestamp { get; init; }

        /// <summary>
        /// The actor which has executed the operation. Maximum length: 255
        /// </summary>
        public string? User { get; init; }

        /// <summary>
        /// The natural key identifier of the associated Entity. Maximum length: 255
        /// </summary>
        public string? AllocatedEntityNId { get; init; }

        /// <summary>
        /// The revision of the associated Entity. Maximum length: 255
        /// </summary>
        public string? AllocatedEntityRevision { get; init; }

        /// <summary>
        /// The Type of the associated Entity. Maximum length: 255
        /// </summary>
        public string? AllocatedEntityType { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Order that uses the tracked Equipment. Maximum length: 255
        /// </summary>
        public string? WorkOrderNId { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Order Operation that uses the tracked Equipment. Maximum
        /// length: 255
        /// </summary>
        public string? WorkOrderOperationNId { get; init; }

        /// <summary>
        /// Represents the Property list of the tracked Equipment.
        /// </summary>
        public List<TrackedPropertyWithAttributesParameterType>? Properties { get; init; }

        /// <summary>
        /// The full name of the actor which has executed the operation. Maximum length: 512
        /// </summary>
        public string? UserFullName { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? PHRId { get; init; }
    }

    /// <summary>
    /// The result returned by PIEquipment_CreateEquipmentOperationTracking.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary identifier of the tracked Equipment record.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
