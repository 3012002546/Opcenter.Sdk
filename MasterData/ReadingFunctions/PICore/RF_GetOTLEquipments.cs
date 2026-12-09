namespace Opcenter.Sdk.MasterData.ReadingFunctions.PICore;

/// <summary>
/// Returns the list of NIds of the children Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetOTLEquipments
    : ReadingFunctionBase<RF_GetOTLEquipments, RF_GetOTLEquipments.Request, RF_GetOTLEquipments.Response>
{
    private RF_GetOTLEquipments()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetOTLEquipments.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentNId">
        /// The natural identifier of the Equipment whose children must be retrieved. Maximum length: 255
        /// </param>
        public Request(string equipmentNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentNId);

            EquipmentNId = equipmentNId;
        }

        /// <summary>
        /// The natural identifier of the Equipment whose children must be retrieved. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetOTLEquipments.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The list of the natural identifiers of the Equipment Configurations contained in the Equipment
        /// Hierarchies calculated starting from the specified Equipment.
        /// </summary>
        public List<string>? EquipmentNIds { get; init; }
    }
}
