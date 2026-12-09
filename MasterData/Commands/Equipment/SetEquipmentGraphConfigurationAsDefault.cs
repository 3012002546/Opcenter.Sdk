namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Sets the specified Equipment Graph Configuration as default.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class SetEquipmentGraphConfigurationAsDefault
    : AppCommandBase<SetEquipmentGraphConfigurationAsDefault, SetEquipmentGraphConfigurationAsDefault.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetEquipmentGraphConfigurationAsDefault(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetEquipmentGraphConfigurationAsDefault.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipGraphConfId">
        /// The primary key identifier of the Equipment Graph Configuration that has to be used as template.
        /// </param>
        public Request(Guid equipGraphConfId)
        {
            EquipGraphConfId = equipGraphConfId;
        }

        /// <summary>
        /// The primary key identifier of the Equipment Graph Configuration that has to be used as template.
        /// </summary>
        public Guid EquipGraphConfId { get; }
    }
}
