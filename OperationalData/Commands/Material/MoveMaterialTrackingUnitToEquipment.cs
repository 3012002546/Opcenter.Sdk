namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Moves a Material Tracking Unit to an Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class MoveMaterialTrackingUnitToEquipment
    : AppCommandBase<MoveMaterialTrackingUnitToEquipment, MoveMaterialTrackingUnitToEquipment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MoveMaterialTrackingUnitToEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MoveMaterialTrackingUnitToEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit.
        /// </param>
        /// <param name="equipmentNId">
        /// The natural key identifier of the Equipment to where the Material Tracking Unit is moved. Maximum
        /// length: 255
        /// </param>
        public Request(Guid id, string equipmentNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentNId);

            Id = id;
            EquipmentNId = equipmentNId;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the Equipment to where the Material Tracking Unit is moved. Maximum
        /// length: 255
        /// </summary>
        public string EquipmentNId { get; }
    }
}
