using Opcenter.Sdk.OperationalData.Entitys.Types.MaterialIssuing.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.MaterialIssuing;

/// <summary>
/// Retrieves all Material Tracking Unit Aggregates from a piece of Equipment.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialIssuing)]
public sealed class RF_GetMTUAsByEquipmentNId
    : ReadingFunctionBase<RF_GetMTUAsByEquipmentNId, RF_GetMTUAsByEquipmentNId.Request, RF_GetMTUAsByEquipmentNId.Response>
{
    private RF_GetMTUAsByEquipmentNId()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetMTUAsByEquipmentNId.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="equipmentNId">
        /// The natural identifier of a piece of Equipment. Maximum length: 255
        /// </param>
        public Request(string equipmentNId)
        {
            ArgumentNullException.ThrowIfNull(equipmentNId);

            EquipmentNId = equipmentNId;
        }

        /// <summary>
        /// The natural identifier of a piece of Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetMTUAsByEquipmentNId.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The list of Material Tracking Unit Aggregates found in the Equipment.
        /// </summary>
        public List<MTUAInfo>? MTUAs { get; init; }
    }
}
