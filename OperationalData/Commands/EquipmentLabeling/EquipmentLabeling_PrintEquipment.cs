namespace Opcenter.Sdk.OperationalData.Commands.EquipmentLabeling;

/// <summary>
/// This command is used to fire a business event when a user has manually requested the printing of an
/// Equipment Label. If the EquipmentId and/or Printer does not have an existing counterpart in the database
/// no event is fired. When successful it returns an empty response. Error code: -12000 Equipment Not Found
/// -12001 Printer Not Found
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentLabeling)]
public sealed class EquipmentLabeling_PrintEquipment
    : AppCommandBase<EquipmentLabeling_PrintEquipment, EquipmentLabeling_PrintEquipment.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentLabeling_PrintEquipment(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentLabeling_PrintEquipment.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentId">
        /// The natural key identifier of the Equipment that is going to be printed.
        /// </param>
        /// <param name="printer">
        /// The name of the printer that will print the Equipment Label. Maximum length: 255
        /// </param>
        public Request(Guid equipmentId, string printer)
        {
            ArgumentNullException.ThrowIfNull(printer);

            EquipmentId = equipmentId;
            Printer = printer;
        }

        /// <summary>
        /// The natural key identifier of the Equipment that is going to be printed.
        /// </summary>
        public Guid EquipmentId { get; }

        /// <summary>
        /// The name of the printer that will print the Equipment Label. Maximum length: 255
        /// </summary>
        public string Printer { get; }
    }
}
