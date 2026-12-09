namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Loads a Material Tracking Unit Aggregate to a given Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class LoadMaterialTrackingUnitAggregateToEquipment
    : AppCommandBase<LoadMaterialTrackingUnitAggregateToEquipment, LoadMaterialTrackingUnitAggregateToEquipment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LoadMaterialTrackingUnitAggregateToEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LoadMaterialTrackingUnitAggregateToEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Tracking Unit Aggregate
        /// </param>
        /// <param name="equipmentNId">
        /// The natural key identifier of the Equipment in which to load the Material Tracking Unit Aggregate.
        /// Maximum length: 255
        /// </param>
        public Request(Guid id, string equipmentNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentNId);

            Id = id;
            EquipmentNId = equipmentNId;
        }

        /// <summary>
        /// The primary key identifier of the Material Tracking Unit Aggregate
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The natural key identifier of the Equipment in which to load the Material Tracking Unit Aggregate.
        /// Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }
    }
}
