namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Lists the Equipment Graph Nodes, containing the specified Material, that are source of the incoming links
/// of the Equipment Graph Node given in input.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetMTUsAndLOTsByMaterialAndEquipmentFlowGraphV2
    : ReadingFunctionBase<RF_GetMTUsAndLOTsByMaterialAndEquipmentFlowGraphV2, RF_GetMTUsAndLOTsByMaterialAndEquipmentFlowGraphV2.Request, RF_GetMTUsAndLOTsByMaterialAndEquipmentFlowGraphV2.Response>
{
    private RF_GetMTUsAndLOTsByMaterialAndEquipmentFlowGraphV2()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetMTUsAndLOTsByMaterialAndEquipmentFlowGraphV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNId">
        /// The natural identifier of the Material. Maximum length: 255
        /// </param>
        /// <param name="equipmentGraphConfigurationNId">
        /// The natureal identifier of the Equipment Graph Configuration the Equipment, identified by
        /// EquipmentNId, belongs to. Maximum length: 255
        /// </param>
        /// <param name="equipmentNId">
        /// The natural identifier of the Equipment. Maximum length: 255
        /// </param>
        public Request(string materialNId, string equipmentGraphConfigurationNId, string equipmentNId)
        {
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(equipmentGraphConfigurationNId);
            ArgumentNullException.ThrowIfNull(equipmentNId);

            MaterialNId = materialNId;
            EquipmentGraphConfigurationNId = equipmentGraphConfigurationNId;
            EquipmentNId = equipmentNId;
        }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The Revision of the Material. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The natureal identifier of the Equipment Graph Configuration the Equipment, identified by
        /// EquipmentNId, belongs to. Maximum length: 255
        /// </summary>
        public string EquipmentGraphConfigurationNId { get; }

        /// <summary>
        /// The natural identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }
    }

    /// <summary>
    /// One record returned by RF_GetMTUsAndLOTsByMaterialAndEquipmentFlowGraphV2.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The list of primary key identifiers of the MTUs wich are Equipment Graph Node sources of incoming
        /// links and contain the Material specified in input.
        /// </summary>
        public List<Guid>? MTUIds { get; init; }

        /// <summary>
        /// The list of primary key identifiers of the Lots wich are Equipment Graph Node sources of incoming
        /// links and contain the Material specified in input.
        /// </summary>
        public List<Guid>? LotIds { get; init; }
    }
}
