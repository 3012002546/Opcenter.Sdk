using Opcenter.Sdk.OperationalData.Entitys.Types.PICore.Contracts;

namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Lists the information on the material contained in the specified Equipment and optionally its children, in
/// terms of MTUs and/or Material Lots. The Equipment must belong to the specified Storage Hierarchy.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetStorageHierarchyEquipmentContentV2
    : ReadingFunctionBase<RF_GetStorageHierarchyEquipmentContentV2, RF_GetStorageHierarchyEquipmentContentV2.Request, RF_GetStorageHierarchyEquipmentContentV2.Response>
{
    private RF_GetStorageHierarchyEquipmentContentV2()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetStorageHierarchyEquipmentContentV2.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="storageHierarchyNId">
        /// The natural key identifier of the Storage Hierarchy. Maximum length: 255
        /// </param>
        /// <param name="equipmentNId">
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </param>
        public Request(string storageHierarchyNId, string equipmentNId)
        {
            ArgumentNullException.ThrowIfNull(storageHierarchyNId);
            ArgumentNullException.ThrowIfNull(equipmentNId);

            StorageHierarchyNId = storageHierarchyNId;
            EquipmentNId = equipmentNId;
        }

        /// <summary>
        /// The natural key identifier of the Storage Hierarchy. Maximum length: 255
        /// </summary>
        public string StorageHierarchyNId { get; }

        /// <summary>
        /// The natural key identifier of the Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }

        /// <summary>
        /// TRUE if the material information must be retrieved for the specified Equipment and its children;
        /// FALSE if the material information must be retrieved for the specified Equipment.
        /// </summary>
        public bool? IncludeChildren { get; init; }

        /// <summary>
        /// The natural identifier of the Unit of Measure that must be used to express the quantity of
        /// material. Maximum length: 255
        /// </summary>
        public string? ReferenceUoMNId { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetStorageHierarchyEquipmentContentV2.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The total quantity of material contained in the MTUs belonging to the Equipment, and optionally
        /// also to its children.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The natural identifier of the Material contained in the MTUs belonging to the Equipment, and
        /// optionally also to its children. If the MTU contains more than one Material, the value of this
        /// property is Multiple. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material contained in the MTUs belonging to the Equipment and, optionally,
        /// also to its children. If there are more revisions of the Material, the value of this property is
        /// Multiple. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The list of material information retrieved for the Equipment and optionally for its children.
        /// </summary>
        public List<MaterialQuantityParameterType>? MaterialQuantities { get; init; }

        /// <summary>
        /// The natural identifier of the Material Lot associated to the MTUs, which belong to the Equipment
        /// and optionally to its children. If more than one Material Lot is associated to an MTU, the value
        /// of this property is Multiple. Maximum length: 255
        /// </summary>
        public string? MaterialLotNId { get; init; }
    }
}
