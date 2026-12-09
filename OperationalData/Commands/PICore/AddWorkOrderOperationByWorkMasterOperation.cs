namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Adds a Work Order Operation, together with its Requirements, to a Work Order, given the data of a Work
/// Master Operation, which has been made available for Work Order enrichment. Checks if the Work Order
/// exists, otherwise it throws the error 10300. Checks if the Work Order is frozen, otherwise it throws the
/// error 10992. Checks if the Work Master exists, otherwise it throws the error 10300. Checks if the State
/// Machine (of the given Work Master Operation) exists, and that this State Machine has an initial status,
/// otherwise it throws the error 10984.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AddWorkOrderOperationByWorkMasterOperation
    : AppCommandBase<AddWorkOrderOperationByWorkMasterOperation, AddWorkOrderOperationByWorkMasterOperation.Request, AddWorkOrderOperationByWorkMasterOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AddWorkOrderOperationByWorkMasterOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AddWorkOrderOperationByWorkMasterOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="workMasterNId">
        /// The Work Master whose operation has to be used as template for the Work Order Operation Maximum
        /// length: 255
        /// </param>
        /// <param name="workMasterOperationNId">
        /// The Operation associated to the given Work Master, to be used as template for the Work Order
        /// Operation Maximum length: 255
        /// </param>
        /// <param name="nId">
        /// The Work Order Operation to be added. Maximum length: 255
        /// </param>
        /// <param name="sequence">
        /// The sequence of the Work Order Operation to be added.
        /// </param>
        /// <param name="id">
        /// The primary key identifier of the Work Order to be updated.
        /// </param>
        /// <param name="workMasterRevision">
        /// The Work Master Revision whose operation has to be used as template for the Work Order Operation
        /// Maximum length: 128.
        /// </param>
        public Request(
            string workMasterNId,
            string workMasterOperationNId,
            string nId,
            int sequence,
            Guid id,
            string workMasterRevision)
        {
            ArgumentNullException.ThrowIfNull(workMasterNId);
            ArgumentNullException.ThrowIfNull(workMasterOperationNId);
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(workMasterRevision);

            WorkMasterNId = workMasterNId;
            WorkMasterOperationNId = workMasterOperationNId;
            NId = nId;
            Sequence = sequence;
            Id = id;
            WorkMasterRevision = workMasterRevision;
        }

        /// <summary>
        /// The Work Master whose operation has to be used as template for the Work Order Operation Maximum
        /// length: 255
        /// </summary>
        public string WorkMasterNId { get; }

        /// <summary>
        /// The Operation associated to the given Work Master, to be used as template for the Work Order
        /// Operation Maximum length: 255
        /// </summary>
        public string WorkMasterOperationNId { get; }

        /// <summary>
        /// The Work Order Operation to be added. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the Work Order Operation to be added. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the Work Order Operation to be added. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The sequence of the Work Order Operation to be added.
        /// </summary>
        public int Sequence { get; }

        /// <summary>
        /// The primary key identifier of the Work Order to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Work Master Revision whose operation has to be used as template for the Work Order Operation
        /// Maximum length: 128.
        /// </summary>
        public string WorkMasterRevision { get; }
    }

    /// <summary>
    /// The result returned by AddWorkOrderOperationByWorkMasterOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Work Order Operation that has been added to the Work Order.
        /// </summary>
        public Guid? WorkOrderOperationId { get; init; }
    }
}
