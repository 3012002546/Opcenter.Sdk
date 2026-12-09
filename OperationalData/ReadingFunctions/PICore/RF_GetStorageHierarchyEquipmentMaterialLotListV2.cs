namespace Opcenter.Sdk.OperationalData.ReadingFunctions.PICore;

/// <summary>
/// Lists the information on the material contained in the specified Equipment and optionally its children, in
/// terms of Material Lots. The Equipment must belong to the specified Storage Hierarchy.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetStorageHierarchyEquipmentMaterialLotListV2
    : ReadingFunctionBase<RF_GetStorageHierarchyEquipmentMaterialLotListV2, RF_GetStorageHierarchyEquipmentMaterialLotListV2.Request, RF_GetStorageHierarchyEquipmentMaterialLotListV2.Response>
{
    private RF_GetStorageHierarchyEquipmentMaterialLotListV2()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetStorageHierarchyEquipmentMaterialLotListV2.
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
        /// The natural key identifier of the piece of Equipment. Maximum length: 255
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
        /// The natural key identifier of the piece of Equipment. Maximum length: 255
        /// </summary>
        public string EquipmentNId { get; }

        /// <summary>
        /// TRUE if the material information must be retrieved for the specified Equipment and its children;
        /// FALSE if the material information must be retrieved for the specified Equipment.
        /// </summary>
        public bool? IncludeChildren { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetStorageHierarchyEquipmentMaterialLotListV2.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The natural key identifier of the Material Lot. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name assigned to the Material Lot. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Material Lot. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Material associated to the Material Lot. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material associated to the Material Lot. If this field is empty, the current
        /// revision is used. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The natural key identifier of the Template used to create the Material Lot. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }
    }
}
