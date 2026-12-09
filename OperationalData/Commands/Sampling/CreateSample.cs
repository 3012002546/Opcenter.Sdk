using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.Sampling;

/// <summary>
/// Creates a Sample in the database to be sent to an external Lab Information Management System through
/// Opcenter Connect MOM in two ways:
/// </summary>
[OpcenterApp(OpcenterApps.Sampling)]
public sealed class CreateSample
    : AppCommandBase<CreateSample, CreateSample.Request, CreateSample.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateSample(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateSample.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The natural key identifier of the associated State Machine. Maximum length: 255
        /// </summary>
        public string? StateMachineNid { get; init; }

        /// <summary>
        /// The natural identifier of the Sampling Task associated to creation of Sample. Maximum length: 255
        /// </summary>
        public string? TaskNId { get; init; }

        /// <summary>
        /// Additional information regarding the Sample to be created. Maximum length: 512
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural identifier of the Material Lot from which Sample is to be created. Maximum length: 255
        /// </summary>
        public string? SampleMaterialLotNId { get; init; }

        /// <summary>
        /// The Revision of the Material Lot from which Sample is to be created. Maximum length: 255
        /// </summary>
        public string? SampleMaterialRevision { get; init; }

        /// <summary>
        /// The natural identifier of the Material from which Sample is to be created. Maximum length: 512
        /// </summary>
        public string? SampleMaterialNId { get; init; }

        /// <summary>
        /// The type of Sample recognized by the Lab Information Management System, to which the Sample is
        /// going to be sent for Quality Control. Maximum length: 512
        /// </summary>
        public string? SampleType { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order associated to Sampling. Maximum length: 255
        /// </summary>
        public string? SampleWorkOrderNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Order Operation associated with the Work Order which is
        /// associated with Sampling. Maximum length: 255
        /// </summary>
        public string? SampleWorkOrderOperationNId { get; init; }

        /// <summary>
        /// The natural identifier of the Work Process that contained the Sampling Task. Maximum length: 255
        /// </summary>
        public string? SampleWorkProcessNId { get; init; }

        /// <summary>
        /// A flag that checks if Sample XML file is to be sent to Opcenter Connect MOM.
        /// </summary>
        public bool? SampleXMLSent { get; init; }

        /// <summary>
        /// The status to be assigned to the Sample.
        /// </summary>
        public StatusParameterType? Status { get; init; }

        /// <summary>
        /// The name of the Sample to be created. Maximum length: 512
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The quantity of the Sample to be created.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts.QuantityParameterType? Quantity { get; init; }

        /// <summary>
        /// The natural identifier of the source MTU from which Sample is to be created. Maximum length: 512
        /// </summary>
        public string? SourceMTUNId { get; init; }

        /// <summary>
        /// The natural identifier of the Sample to be created. If you call this command from a composite
        /// command, you can manually enter a natural identifier for the Sample. If the command executes in
        /// succession to the CreateSampleFromTask command, it recieves the NId value from the
        /// CreateSampleFromTask command. Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment configured for the Sample to be created, as its
        /// destination. Maximum length: 255
        /// </summary>
        public string? DestinationEquipmentNId { get; init; }

        /// <summary>
        /// A flag that checks if Sample XML file is to be sent to Opcenter Connect MOM. A True value means
        /// the XML file must be sent for exchanging with external Lab Information Management System.
        /// </summary>
        public bool? SendSampleToExternalSystem { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment configured for the Sample to be created, as its source.
        /// Maximum length: 255
        /// </summary>
        public string? SourceEquipmentNId { get; init; }

        /// <summary>
        /// Represents the reason of executing an operation, to a functional transaction.For example, when the
        /// value configured for this field is passed as input to a Functional Transaction, it helps to
        /// populate the corresponding fields of ApplicationLogExtension Entity. Maximum length: 512
        /// </summary>
        public string? ReasonCode { get; init; }

        /// <summary>
        /// The version of Sample Type received from the LIMS. Maximum length: 255
        /// </summary>
        public string? Version { get; init; }

        /// <summary>
        /// The identifier of the related Inspection Order if any. Maximum length: 255
        /// </summary>
        public string? InspectionOrderNId { get; init; }

        /// <summary>
        /// The identifier of the related Inspection Order Operation if any. Maximum length: 255
        /// </summary>
        public string? InspectionOrderOperationNId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool? IsInspectionTask { get; init; }
    }

    /// <summary>
    /// The result returned by CreateSample.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the created Sample.
        /// </summary>
        public Guid? SampleID { get; init; }

        /// <summary>
        /// The natural identifier of the newly created MTU. Maximum length: 255
        /// </summary>
        public string? SampleMTUNId { get; init; }
    }
}
