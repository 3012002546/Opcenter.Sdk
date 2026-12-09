namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Updates the value of an Equipment Property Attribute. The Equipment is identified by the Equipment
/// Configuration Id, starting from which it has been created.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentPropertyAttribute
    : AppCommandBase<UpdateEquipmentPropertyAttribute, UpdateEquipmentPropertyAttribute.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentPropertyAttribute(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentPropertyAttribute.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentConfigurationId">
        /// The primary key identifier of the Equipment Configuration.
        /// </param>
        /// <param name="equipmentConfigurationPropertyNId">
        /// The natural key identifier of the Equipment Configuration Property. Maximum length: 255
        /// </param>
        /// <param name="equipmentConfigurationPropertyAttributeNId">
        /// The natural key identifier of the Equipment Configuration Property Attribute. Maximum length: 255
        /// </param>
        public Request(
            Guid equipmentConfigurationId,
            string equipmentConfigurationPropertyNId,
            string equipmentConfigurationPropertyAttributeNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentConfigurationPropertyNId);
            ArgumentNullException.ThrowIfNull(equipmentConfigurationPropertyAttributeNId);

            EquipmentConfigurationId = equipmentConfigurationId;
            EquipmentConfigurationPropertyNId = equipmentConfigurationPropertyNId;
            EquipmentConfigurationPropertyAttributeNId = equipmentConfigurationPropertyAttributeNId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Configuration.
        /// </summary>
        public Guid EquipmentConfigurationId { get; }

        /// <summary>
        /// The natural key identifier of the Equipment Configuration Property. Maximum length: 255
        /// </summary>
        public string EquipmentConfigurationPropertyNId { get; }

        /// <summary>
        /// The natural key identifier of the Equipment Configuration Property Attribute. Maximum length: 255
        /// </summary>
        public string EquipmentConfigurationPropertyAttributeNId { get; }

        /// <summary>
        /// The value of the Equipment Configuration Property Attribute. Maximum length: 255
        /// </summary>
        public string? EquipmentConfigurationPropertyAttributeValue { get; init; }

        /// <summary>
        /// The value of the related Engineering Property Attribute Operational flag.
        /// </summary>
        public bool? EquipmentConfigurationPropertyAttributeOperational { get; init; }
    }
}
