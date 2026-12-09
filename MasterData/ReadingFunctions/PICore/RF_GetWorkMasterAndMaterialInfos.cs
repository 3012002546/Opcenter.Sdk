using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.PICore;

/// <summary>
/// Retrieves the main properties of the specified Work Master. If no Work Master is not specified the reading
/// function returns the list of Work Masters defined in the system.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetWorkMasterAndMaterialInfos
    : ReadingFunctionBase<RF_GetWorkMasterAndMaterialInfos, RF_GetWorkMasterAndMaterialInfos.Request, RF_GetWorkMasterAndMaterialInfos.Response>
{
    private RF_GetWorkMasterAndMaterialInfos()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetWorkMasterAndMaterialInfos.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The unique key identifier of the Work Master.
        /// </summary>
        public Guid? WorkMasterId { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetWorkMasterAndMaterialInfos.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The unique key identifier of the Work Master.
        /// </summary>
        public Guid Id { get; init; }

        /// <summary>
        /// The natural identifier of the Work Master. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The name of the Work Master. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialNId { get; init; }

        /// <summary>
        /// The name of the Material. Maximum length: 255
        /// </summary>
        public string? MaterialName { get; init; }

        /// <summary>
        /// Additional information on the Material. Maximum length: 255
        /// </summary>
        public string? MaterialDescription { get; init; }

        /// <summary>
        /// The Revision of the Material. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The revision of the Work Master. Maximum length: 128.
        /// </summary>
        public string? Revision { get; init; }

        /// <summary>
        /// Additional information on the Work Master. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Type of activity (for example: Inbound, Manufacturing, Packaging) or type of process (for example:
        /// R&amp;D, Validation, Production). Maximum length: 255
        /// </summary>
        public string? Type { get; init; }

        /// <summary>
        /// The natural identifier of the Material Group the Material belongs to . Maximum length: 255
        /// </summary>
        public string? MaterialGroupNId { get; init; }

        /// <summary>
        /// The quantity of Material in terms of value and Unit of Measure.
        /// </summary>
        public QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// TRUE if the revision of the Work Master is current; FALSE otherwise.
        /// </summary>
        public bool? IsCurrent { get; init; }

        /// <summary>
        /// TRUE if the Work Master is locked; FALSE otherwise.
        /// </summary>
        public bool? IsLocked { get; init; }

        /// <summary>
        /// TRUE if the Work Master is frozen; FALSE otherwise.
        /// </summary>
        public bool? IsFrozen { get; init; }

        /// <summary>
        /// TRUE if you want the operations, added to the Work Master, to be, by default, available as
        /// Template. This means that the Work Master Operations, together with their specifications, can be
        /// added to another Work Master or, at runtime, to a Work Order even if it has not been generated
        /// starting from the Work Master you are currently configuring. FALSE otherwise.
        /// </summary>
        public bool? AvailableAsTemplate { get; init; }

        /// <summary>
        /// The time of creation of the Work Master revision.
        /// </summary>
        public DateTimeOffset? CreatedOn { get; init; }

        /// <summary>
        /// The time of the last update of the Work Master revision.
        /// </summary>
        public DateTimeOffset? LastUpdatedOn { get; init; }

        /// <summary>
        /// TRUE if the Work Master can be physically deleted; FALSE otherwise.
        /// </summary>
        public bool? ToBeCleaned { get; init; }

        /// <summary>
        /// The revision of the Work Master , starting from which the current Work Master revision has been
        /// created. Maximum length: 128.
        /// </summary>
        public string? SourceRevision { get; init; }

        /// <summary>
        /// The Data Segregation tags of Work Master revision.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts.SegregationTagType>? SegregationTags { get; init; }
    }
}
