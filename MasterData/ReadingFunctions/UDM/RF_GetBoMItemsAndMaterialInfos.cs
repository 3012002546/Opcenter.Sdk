using Opcenter.Sdk.MasterData.Entitys.Types.UDM_MS.Contracts;
using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.UDM;

/// <summary>
/// Retrieves the main properties of BoM items and the associated material info. At least the id of the BoM or
/// the id of the item should be specified. If the id of the item is not specified, all items of the BoM will
/// be returned.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class RF_GetBoMItemsAndMaterialInfos
    : ReadingFunctionBase<RF_GetBoMItemsAndMaterialInfos, RF_GetBoMItemsAndMaterialInfos.Request, RF_GetBoMItemsAndMaterialInfos.Response>
{
    private RF_GetBoMItemsAndMaterialInfos()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetBoMItemsAndMaterialInfos.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The unique identifier of the Bill of Materials.
        /// </summary>
        public Guid? BoM_id { get; init; }

        /// <summary>
        /// The unique identifier of the Bill of Materials Item.
        /// </summary>
        public Guid? BoM_Item_id { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetBoMItemsAndMaterialInfos.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The unique identifier of the Bill of Materials.
        /// </summary>
        public Guid BillOfMaterials_Id { get; init; }

        /// <summary>
        /// The unique identifier of the Bill of Materials Item.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The natural key identifier of the Bill of Materials Item. Maximum length: 255
        /// </summary>
        public string NId { get; init; } = string.Empty;

        /// <summary>
        /// The name assigned to the Bill of Materials Item. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Bill of Materials Item. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The Alternative Type of the Bill of Materials.
        /// </summary>
        public AlternativeParameterType Alternative { get; init; } = null!;

        /// <summary>
        /// The natural key identifier of the Material related to the Bill of Materials Item. Maximum length:
        /// 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The revision of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The name of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// The description of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialDescription { get; init; }

        /// <summary>
        /// The actual quantity of the Bill of Materials Item.
        /// </summary>
        public QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The sequence number of the Bill of Materials Item.
        /// </summary>
        public int? Sequence { get; init; }

        /// <summary>
        /// The natural key identifier of the Bill of Materials Item Operation. Maximum length: 255
        /// </summary>
        public string? OperationNId { get; init; }

        /// <summary>
        /// The revision of the Bill of Materials Item Operation. Maximum length: 128.
        /// </summary>
        public string? OperationRevision { get; init; }

        /// <summary>
        /// Indicates if the Material specified can be used as it is or if there is a BoM associated to it
        /// within a Material Production Rule.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.LinkType UseBillOfMaterials { get; init; }

        /// <summary>
        /// The natural key identifier of the Material Group NId related to the Bill of Materials Item.
        /// Maximum length: 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }

        /// <summary>
        /// TRUE if the BoM Item is locked; FALSE otherwise.
        /// </summary>
        public bool? IsLocked { get; init; }

        /// <summary>
        /// TRUE if the BoM Item is frozen; FALSE otherwise.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// The time of creation of the BoM Item.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The time of the last update of the BoM Item.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// TRUE if the BoM Item can be physically deleted; FALSE otherwise.
        /// </summary>
        public bool? ToBeCleaned { get; init; }
    }
}
