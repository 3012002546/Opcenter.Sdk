namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Updates the value of an Equipment Property.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentProperty
    : AppCommandBase<UpdateEquipmentProperty, UpdateEquipmentProperty.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentProperty(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentProperty.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationId">
        /// The primary key identifier of the related Engineering.
        /// </param>
        /// <param name="equipmentConfigurationPropertyNId">
        /// The natural key identifier of the related Engineering Property updated. Maximum length: 255
        /// </param>
        public Request(Guid equipmentConfigurationId, string equipmentConfigurationPropertyNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentConfigurationPropertyNId);

            EquipmentConfigurationId = equipmentConfigurationId;
            EquipmentConfigurationPropertyNId = equipmentConfigurationPropertyNId;
        }

        /// <summary>
        /// The primary key identifier of the related Engineering.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }

        /// <summary>
        /// The natural key identifier of the related Engineering Property updated. Maximum length: 255
        /// </summary>
        public string EquipmentConfigurationPropertyNId { get; }

        /// <summary>
        /// The value of the Property. Maximum length: 512
        /// </summary>
        public string? EquipmentConfigurationPropertyValue { get; init; }

        /// <summary>
        /// The value of the related Engineering Property Operational flag.
        /// </summary>
        public bool? EquipmentConfigurationPropertyOperational { get; init; }
    }
}
