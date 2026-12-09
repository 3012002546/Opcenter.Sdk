using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.UDM;

/// <summary>
/// Retrieves the main properties of BoMs and the associated material info. If the id of the BoM is not
/// specified, all items of the BoM will be returned.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class RF_GetBoMAndMaterialInfos
    : ReadingFunctionBase<RF_GetBoMAndMaterialInfos, RF_GetBoMAndMaterialInfos.Request, RF_GetBoMAndMaterialInfos.Response>
{
    private RF_GetBoMAndMaterialInfos()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetBoMAndMaterialInfos.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The unique identifier of the Bill of Materials.
        /// </summary>
        public Guid? Id { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetBoMAndMaterialInfos.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The unique identifier of the Bill of Materials.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The natural key identifier of the Bill of Materials. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name assigned to the Bill of Materials. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Addition information on the Bill of Materials. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The revision of the Bill Of Material. Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// TRUE if the revision of the Bill Of Materials is current; FALSE otherwise.
        /// </summary>
        public bool? IsCurrent { get; init; }

        /// <summary>
        /// The reference quantity of the Bill of Materials.
        /// </summary>
        public QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// TRUE if the Bill Of Materials is locked; FALSE otherwise.
        /// </summary>
        public bool? IsLocked { get; init; }

        /// <summary>
        /// The natural key identifier of the Bill of Materials template. The Default template is used
        /// whenever a template is not specified. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The name of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// The revision of the Material. If this field is empty, the current revision of the Material is
        /// used. Maximum length: 255
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The time of creation of the Bill Of Materials.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The time of the last update of the Bill Of Materials.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// TRUE if the Bill Of Materials can be physically deleted; FALSE otherwise.
        /// </summary>
        public bool? ToBeCleaned { get; init; }

        /// <summary>
        /// The revision of the Bill Of Materials , starting from which the current Bill Of Materials revision
        /// has been created. Maximum length: 255
        /// </summary>
        public string? SourceRevision { get; init; }

        /// <summary>
        /// The natural identifier of the Material Group the Material belongs to. Maximum length: 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }

        /// <summary>
        /// The Data Segregation tags of Bill Of Materials revision.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.UDM.Contracts.SegregationTagType>? SegregationTags { get; init; }
    }
}
