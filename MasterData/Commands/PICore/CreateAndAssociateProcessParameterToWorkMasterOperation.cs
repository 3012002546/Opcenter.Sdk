using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Create a process parameter and associates it to a Work Master. Whenever you define a new parameter, the
/// system stores it into a catalog allowing you to assign this parameter to other Work Masters, to Parameter
/// Specification and Work Orders.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateAndAssociateProcessParameterToWorkMasterOperation
    : AppCommandBase<CreateAndAssociateProcessParameterToWorkMasterOperation, CreateAndAssociateProcessParameterToWorkMasterOperation.Request, CreateAndAssociateProcessParameterToWorkMasterOperation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateAndAssociateProcessParameterToWorkMasterOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateAndAssociateProcessParameterToWorkMasterOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="parameterNId">
        /// The natural identifier of the parameter. Maximum length: 255
        /// </param>
        /// <param name="workMasterOperationId">
        /// The identifier of the Work Master Operation to which the process parameter must be associated.
        /// </param>
        public Request(string parameterNId, Guid workMasterOperationId)
        {
            ArgumentNullException.ThrowIfNull(parameterNId);

            ParameterNId = parameterNId;
            WorkMasterOperationId = workMasterOperationId;
        }

        /// <summary>
        /// The natural identifier of the parameter. Maximum length: 255
        /// </summary>
        public string ParameterNId { get; }

        /// <summary>
        /// The name assigned to the parameter. Maximum length: 255.
        /// </summary>
        public string? ParameterName { get; init; }

        /// <summary>
        /// Additional information on the parameter. Maximum length: 512.
        /// </summary>
        public string? ParameterDescription { get; init; }

        /// <summary>
        /// The default target value of the parameter. Maximum length: 255
        /// </summary>
        public string? ParameterTargetValue { get; init; }

        /// <summary>
        /// The data type of the parameter. If empty the data type is set to String
        /// </summary>
        public SupportedTypes? ParameterType { get; init; }

        /// <summary>
        /// The Unit of Measure used to express the target value of the parameter. Maximum length: 255
        /// </summary>
        public string? ParameterUoMNId { get; init; }

        /// <summary>
        /// The identifier of the Work Master Operation to which the process parameter must be associated.
        /// </summary>
        public Guid WorkMasterOperationId { get; }

        /// <summary>
        /// Lowest limit of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterLimitLow { get; init; }

        /// <summary>
        /// Lowest tolerance of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterToleranceLow { get; init; }

        /// <summary>
        /// Highest tolerance of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterToleranceHigh { get; init; }

        /// <summary>
        /// Highest limit of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterLimitHigh { get; init; }

        /// <summary>
        /// Specifies if the target value must be scaled (according to the Order or Work Master/Work Order
        /// quantity) before to start the process.
        /// </summary>
        public bool? IsScaled { get; init; }

        /// <summary>
        /// Defines if the limits and tolerances are expressed in % instead of the value of ParameterUoMNId.
        /// </summary>
        public bool? IsLimitsInPercentage { get; init; }

        /// <summary>
        /// The Process Definition corresponding to the Process Definition of deviation to launch if any limit
        /// is reached during the process. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionNId { get; init; }

        /// <summary>
        /// Revision of the Process Definition. An empty field implies the use of the current revision of the
        /// Process Definition. Maximum length: 128.
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// Indicates that the current revision of the given Process Definition will be retrieved during
        /// runtime. If set to true, any previous value of the property ProcessDefinitionRevision will be
        /// deleted.
        /// </summary>
        public bool? SetToUseCurrentRevisionOfProcessDefinition { get; init; }

        /// <summary>
        /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced
        /// to generate Production History Record.
        /// </summary>
        public bool? TraceChangeDetails { get; init; }
    }

    /// <summary>
    /// The result returned by CreateAndAssociateProcessParameterToWorkMasterOperation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the parameter that has been created.
        /// </summary>
        public Guid? ParameterId { get; init; }
    }
}
