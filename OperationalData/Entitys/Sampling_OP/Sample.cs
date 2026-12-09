using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Reading;

namespace Opcenter.Sdk.OperationalData.Entitys.Sampling_OP;

/// <summary>
/// Defines a Sample (MTU) which is to be sent to an external system for quality testing.
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public class Sample : Entity<Sample>
{
    /// <summary>
    /// The name assigned to the Sample. Maximum length: 512
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Additional information on the Sample. Maximum length: 512
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The quantity of Sample to be sent to an external system for quality testing.
    /// </summary>
    public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Reading.QuantityType? Quantity { get; set; }

    /// <summary>
    /// The current status of the Sample based on the State Machine associated.
    /// </summary>
    public StatusType? Status { get; set; }

    /// <summary>
    /// The identifier of the Sampling Task associated with the Sample.
    /// </summary>
    public Guid? TaskID { get; set; }

    /// <summary>
    /// The user who created the Sample. Maximum length: 255
    /// </summary>
    public string? User { get; set; }

    /// <summary>
    /// The type of Sample (recognized by the external system). Maximum length: 512
    /// </summary>
    public string? SampleType { get; set; }

    /// <summary>
    /// The identifier of the source Material Tracking Unit from which a Sample is to be created. Maximum
    /// length: 512
    /// </summary>
    public string? SourceMTUNId { get; set; }

    /// <summary>
    /// The natural identifier of the Sample. Maximum length: 255 Part of the logical key in the Opcenter
    /// model.
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// The flag to check if Sample is sent to external system. A value True indicates Sample is sent to the
    /// external system, whereas, a value False indicates only Sample entity is created in the database, but
    /// the data is not sent to the external system. Default: false
    /// </summary>
    public bool? SampleXMLSent { get; set; }

    /// <summary>
    /// The unique identifier of the Material related to the Material Lot. Maximum length: 255
    /// </summary>
    public string? SampleMaterialUId { get; set; }

    /// <summary>
    /// The Revision of Material associated with the Material Lot. Maximum length: 255
    /// </summary>
    public string? SampleMaterialRevision { get; set; }

    /// <summary>
    /// The identifier of the Material Lot to which the Source MTU is associated.
    /// </summary>
    public Guid? SampleMaterialLotId { get; set; }

    /// <summary>
    /// The identifier of the created Sample MTU.
    /// </summary>
    public Guid? SampleMTUId { get; set; }

    /// <summary>
    /// The identifier of the Work Process to which the Sampling Task is associated.
    /// </summary>
    public Guid? SampleWorkProcessId { get; set; }

    /// <summary>
    /// The identifier of the Work Order to which the Sampling Task is associated.
    /// </summary>
    public Guid? SampleWorkOrderId { get; set; }

    /// <summary>
    /// The identifier of the Work Order Operation to which the Sampling Task is associated.
    /// </summary>
    public Guid? SampleWorkOrderOperationId { get; set; }

    /// <summary>
    /// The natural identifier of the Material related to the Material Lot. Maximum length: 255
    /// </summary>
    public string? SampleMaterialNId { get; set; }

    /// <summary>
    /// The natural identifier of the Work Order to which the Sampling Task is associated. Maximum length: 255
    /// </summary>
    public string? SampleWorkOrderNId { get; set; }

    /// <summary>
    /// The natural identifier of the Work Order Operation to which the Sampling Task is associated. Maximum
    /// length: 255
    /// </summary>
    public string? SampleWorkOrderOperationNId { get; set; }

    /// <summary>
    /// The natural identifier of the Material Lot to which the Source MTU is associated. Maximum length: 255
    /// </summary>
    public string? SampleMaterialLotNId { get; set; }

    /// <summary>
    /// The natural identifier of the Work Process to which the Sampling Task is associated. Maximum length:
    /// 255
    /// </summary>
    public string? SampleWorkProcessNId { get; set; }

    /// <summary>
    /// The natural identifier of the created Sample MTU. Maximum length: 255
    /// </summary>
    public string? SampleMTUNId { get; set; }

    /// <summary>
    /// The natural identifier of the Sampling Task associated with the Sample. Maximum length: 255
    /// </summary>
    public string? TaskNId { get; set; }

    /// <summary>
    /// The version of the Sample Type received from the LIMS. Maximum length: 255
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// The natural identifier of the Equipment configured for the Sample to be created, as its destination.
    /// Maximum length: 255
    /// </summary>
    public string? EquipmentNId { get; set; }

    /// <summary>
    /// The current status of the Sample based on the State Machine associated. Maximum length: 255
    /// </summary>
    public string? SampleStatus { get; set; }

    /// <summary>
    /// The identifier of the related Inspection Order if any. Maximum length: 255
    /// </summary>
    public string? InspectionOrder { get; set; }

    /// <summary>
    /// The identifier of the related Inspection Order Operation if any. Maximum length: 255
    /// </summary>
    public string? InspectionOrderOperation { get; set; }

    /// <summary>
    /// The Opcenter SampleResults field.
    /// </summary>
    public List<SampleResult>? SampleResults { get; set; }
}
