using Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Updates the Unit based Inspection Execution Engine.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateUnitBasedInspectionExecutionCounter
    : AppCommandBase<UpdateUnitBasedInspectionExecutionCounter, UpdateUnitBasedInspectionExecutionCounter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateUnitBasedInspectionExecutionCounter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateUnitBasedInspectionExecutionCounter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNId">
        /// The natural identifier of the Material. Maximum length: 255
        /// </param>
        /// <param name="materialRevision">
        /// The revision of the Material. Maximum length: 255
        /// </param>
        /// <param name="runtimeCharacteristicRepresentationInfo">
        /// The information of RuntimeCharacteristicRepresentation, PartBasedInspectionExecutionCriteria and
        /// Equipment.
        /// </param>
        /// <param name="producedQuantity">
        /// The quantity of produced items.
        /// </param>
        public Request(
            string materialNId,
            string materialRevision,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts.RuntimeCharacteristicRepresentationInfo> runtimeCharacteristicRepresentationInfo,
            decimal producedQuantity)
        {
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(materialRevision);
            ArgumentNullException.ThrowIfNull(runtimeCharacteristicRepresentationInfo);

            MaterialNId = materialNId;
            MaterialRevision = materialRevision;
            RuntimeCharacteristicRepresentationInfo = runtimeCharacteristicRepresentationInfo;
            ProducedQuantity = producedQuantity;
        }

        /// <summary>
        /// The natural identifier of the Material. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The revision of the Material. Maximum length: 255
        /// </summary>
        public string MaterialRevision { get; }

        /// <summary>
        /// The identifier of the Operation. Maximum length: 255
        /// </summary>
        public string? ReferencedOperation { get; init; }

        /// <summary>
        /// The information of RuntimeCharacteristicRepresentation, PartBasedInspectionExecutionCriteria and
        /// Equipment.
        /// </summary>
        public List<RuntimeCharacteristicRepresentationInfo> RuntimeCharacteristicRepresentationInfo { get; }

        /// <summary>
        /// The quantity of produced items.
        /// </summary>
        public decimal ProducedQuantity { get; }

        /// <summary>
        /// The natural identifier of the Runtime Characteristic Representation Container. Maximum length: 255
        /// </summary>
        public string? RuntimeChrReprContainerNId { get; init; }

        /// <summary>
        /// Indicates whether the system must check if mandatory quality executions are completed. If the flag
        /// is set to True, the system skips the check and if the flag does not have a value or is set to
        /// False, the system performs the check.
        /// </summary>
        public bool? SkipMandatoryExecutionsCompletedCheck { get; init; }

        /// <summary>
        /// The identifier of the related Work Order. Maximum length: 255
        /// </summary>
        public string? ReferencedWorkOrder { get; init; }

        /// <summary>
        /// The identifier of the related Inspection Order if any. Maximum length: 255
        /// </summary>
        public string? InspectionOrder { get; init; }

        /// <summary>
        /// The identifier of the related Inspection Order Operation if any. Maximum length: 255
        /// </summary>
        public string? InspectionOrderOperation { get; init; }

        /// <summary>
        /// A unique identifier for a chain of commands that get triggered for executing an inspection engine
        /// when inspection frequency (Part based, Unit based or Time based), Manufacturing Equipment and
        /// Referenced Material are same across Inspection Operations.
        /// </summary>
        public Guid? TriggeredCommandChainId { get; init; }
    }
}
