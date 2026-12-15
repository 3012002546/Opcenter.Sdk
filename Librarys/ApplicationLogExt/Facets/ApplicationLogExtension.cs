using Opcenter.Sdk.Librarys.ALG_OP.Entities;

namespace Opcenter.Sdk.Librarys.ApplicationLogExt.Facets;

/// <summary>
/// The ApplicationLogExtension facet published by ApplicationLogExt for ApplicationLog.
/// </summary>
public interface IApplicationLogExtension : IApplicationLogFacet
{
    /// <summary>
    /// The message that is written in Appliation Log, in English. Maximum length: Max
    /// </summary>
    string? LongMessage { get; }

    /// <summary>
    /// The natural identifier of the Order. Maximum length: 255
    /// </summary>
    string? OrderNId { get; }

    /// <summary>
    /// The natural identifier of the Work Order. Maximum length: 255
    /// </summary>
    string? WorkOrderNId { get; }

    /// <summary>
    /// The natural identifier of the Work Order Operation. Maximum length: 255
    /// </summary>
    string? WorkOrderOperationNId { get; }

    /// <summary>
    /// The natural identifier of the Work Process. Maximum length: 255
    /// </summary>
    string? WorkProcessNId { get; }

    /// <summary>
    /// The natural identifier of the Task. Maximum length: 255
    /// </summary>
    string? TaskNId { get; }

    /// <summary>
    /// The natural identifier of the Material. Maximum length: 255
    /// </summary>
    string? MaterialNId { get; }

    /// <summary>
    /// The sequence number of the item involved in the operation.
    /// </summary>
    int? Sequence { get; }

    /// <summary>
    /// The natural identifier of the piece of the Equiment. Maximum length: 255
    /// </summary>
    string? EquipmentNId { get; }

    /// <summary>
    /// Defines the reason why the operation has been performed. Maximum length: 512
    /// </summary>
    string? ReasonCode { get; }

    /// <summary>
    /// The natural identifier of the Sample. Maximum length: 255
    /// </summary>
    string? SampleNId { get; }

    /// <summary>
    /// Time (in UTC) when the operation was executed.
    /// </summary>
    DateTimeOffset? TimeStamp { get; }

    /// <summary>
    /// The actor which has executed the operation. Maximum length: 255
    /// </summary>
    string? User { get; }

    /// <summary>
    /// The natural identifier of the MTU. Maximum length: 255
    /// </summary>
    string? MTUNId { get; }

    /// <summary>
    /// The natural identifier of the Lot. Maximum length: 255
    /// </summary>
    string? LotNId { get; }

    /// <summary>
    /// Specifies how the parameters of the post-action are involved in the operation: INPUT , they specify
    /// the context when the operation starts; for example in the move operation they characterize the
    /// source; OUTPUT , they specify the context when the operation execution is completed; for example in
    /// the move operation they characterize the source. Maximum length: 255
    /// </summary>
    string? Direction { get; }

    /// <summary>
    /// The operation that is writing on the ApplicationLog. Maximum length: 255
    /// </summary>
    string? Action { get; }

    /// <summary>
    /// The revision of the Material.
    /// </summary>
    string? MaterialRevision { get; }

    /// <summary>
    /// The WorkMasterNId value.
    /// </summary>
    string? WorkMasterNId { get; }

    /// <summary>
    /// The WorkMasterRevision value.
    /// </summary>
    string? WorkMasterRevision { get; }

    /// <summary>
    /// The WorkOrderType value.
    /// </summary>
    string? WorkOrderType { get; }
}

/// <summary>
/// The ApplicationLogExt extension of ApplicationLog.
/// </summary>
public sealed class ApplicationLogExtension : ApplicationLogFacet, IApplicationLogExtension
{
    /// <inheritdoc />
    public string? LongMessage { get; set; }

    /// <inheritdoc />
    public string? OrderNId { get; set; }

    /// <inheritdoc />
    public string? WorkOrderNId { get; set; }

    /// <inheritdoc />
    public string? WorkOrderOperationNId { get; set; }

    /// <inheritdoc />
    public string? WorkProcessNId { get; set; }

    /// <inheritdoc />
    public string? TaskNId { get; set; }

    /// <inheritdoc />
    public string? MaterialNId { get; set; }

    /// <inheritdoc />
    public int? Sequence { get; set; }

    /// <inheritdoc />
    public string? EquipmentNId { get; set; }

    /// <inheritdoc />
    public string? ReasonCode { get; set; }

    /// <inheritdoc />
    public string? SampleNId { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? TimeStamp { get; set; }

    /// <inheritdoc />
    public string? User { get; set; }

    /// <inheritdoc />
    public string? MTUNId { get; set; }

    /// <inheritdoc />
    public string? LotNId { get; set; }

    /// <inheritdoc />
    public string? Direction { get; set; }

    /// <inheritdoc />
    public string? Action { get; set; }

    /// <inheritdoc />
    public string? MaterialRevision { get; set; }

    /// <inheritdoc />
    public string? WorkMasterNId { get; set; }

    /// <inheritdoc />
    public string? WorkMasterRevision { get; set; }

    /// <inheritdoc />
    public string? WorkOrderType { get; set; }
}
