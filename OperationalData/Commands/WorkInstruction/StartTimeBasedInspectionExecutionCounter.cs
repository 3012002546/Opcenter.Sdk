using Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Activate the Time based Inspection Counter
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class StartTimeBasedInspectionExecutionCounter
    : AppCommandBase<StartTimeBasedInspectionExecutionCounter, StartTimeBasedInspectionExecutionCounter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public StartTimeBasedInspectionExecutionCounter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for StartTimeBasedInspectionExecutionCounter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialNId">
        /// The NId of the Material. Maximum length: 255
        /// </param>
        /// <param name="materialRevision">
        /// The revision of the Material. Maximum length: 255
        /// </param>
        /// <param name="runtimeCharacteristicRepresentationInfo">
        /// The information of Runtime Characteristic Representation, Time Based Inspection Execution Criteria
        /// and Equipment.
        /// </param>
        public Request(
            string materialNId,
            string materialRevision,
            List<Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts.RuntimeCharacteristicRepresentationInfo> runtimeCharacteristicRepresentationInfo)
        {
            ArgumentNullException.ThrowIfNull(materialNId);
            ArgumentNullException.ThrowIfNull(materialRevision);
            ArgumentNullException.ThrowIfNull(runtimeCharacteristicRepresentationInfo);

            MaterialNId = materialNId;
            MaterialRevision = materialRevision;
            RuntimeCharacteristicRepresentationInfo = runtimeCharacteristicRepresentationInfo;
        }

        /// <summary>
        /// The NId of the Material. Maximum length: 255
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The revision of the Material. Maximum length: 255
        /// </summary>
        public string MaterialRevision { get; }

        /// <summary>
        /// The identifier of the Operation. This parameter is optional. Maximum length: 255
        /// </summary>
        public string? ReferencedOperation { get; init; }

        /// <summary>
        /// The information of Runtime Characteristic Representation, Time Based Inspection Execution Criteria
        /// and Equipment.
        /// </summary>
        public List<RuntimeCharacteristicRepresentationInfo> RuntimeCharacteristicRepresentationInfo { get; }

        /// <summary>
        /// The NId of the Runtime Characteristic Representation Container. Maximum length: 255
        /// </summary>
        public string? RuntimeChrReprContainerNId { get; init; }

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
