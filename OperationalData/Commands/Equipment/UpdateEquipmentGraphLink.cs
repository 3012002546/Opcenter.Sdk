namespace Opcenter.Sdk.OperationalData.Commands.Equipment;

/// <summary>
/// Synchronizes the Equipment Graph link with the Equipment Graph Link Configuration.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class UpdateEquipmentGraphLink
    : AppCommandBase<UpdateEquipmentGraphLink, UpdateEquipmentGraphLink.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateEquipmentGraphLink(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateEquipmentGraphLink.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentGraphLinkConfigurationId">
        /// The primary key identifier of the Equipment Graph Link Configuration.
        /// </param>
        public Request(Guid equipmentGraphLinkConfigurationId)
        {
            EquipmentGraphLinkConfigurationId = equipmentGraphLinkConfigurationId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Link Configuration.
        /// </summary>
        public Guid EquipmentGraphLinkConfigurationId { get; }
    }
}
