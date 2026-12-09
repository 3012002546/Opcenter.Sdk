namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Permits to modify an Equipment Property Attribute if its Operational value is set to true.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class SetEquipmentPropertyAttributeValue
    : AppCommandBase<SetEquipmentPropertyAttributeValue, SetEquipmentPropertyAttributeValue.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetEquipmentPropertyAttributeValue(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetEquipmentPropertyAttributeValue.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentPropertyAttributeId">
        /// The primary key identifier of the Equipment Property Attribute to be modified.
        /// </param>
        public Request(Guid equipmentPropertyAttributeId)
        {
            EquipmentPropertyAttributeId = equipmentPropertyAttributeId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Property Attribute to be modified.
        /// </summary>
        public Guid EquipmentPropertyAttributeId { get; }

        /// <summary>
        /// The value of the Equipment Property Attribute. Maximum length: 512
        /// </summary>
        public string? EquipmentPropertyAttributeValue { get; init; }
    }
}
