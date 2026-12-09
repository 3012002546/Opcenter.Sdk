namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Permits to modify an Equipment Property if its Operational value is set to true.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class SetEquipmentPropertyValue
    : AppCommandBase<SetEquipmentPropertyValue, SetEquipmentPropertyValue.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetEquipmentPropertyValue(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetEquipmentPropertyValue.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentPropertyId">
        /// The primary key identifier of the Equipment Property to be modified.
        /// </param>
        public Request(Guid equipmentPropertyId)
        {
            EquipmentPropertyId = equipmentPropertyId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Property to be modified.
        /// </summary>
        public Guid EquipmentPropertyId { get; }

        /// <summary>
        /// The value of the Equipment Property. Maximum length: 512
        /// </summary>
        public string? EquipmentPropertyValue { get; init; }
    }
}
