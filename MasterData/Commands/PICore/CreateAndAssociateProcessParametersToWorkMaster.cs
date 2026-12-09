using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Creates a process Parameter and associates it to a Work Master. Whenever you define a new Parameter, the
/// system stores this Parameter into a catalog. Then this catalog Parameter is available to be used as Work
/// Master Parameters, Parameter Specifications of Work Master Operation, and Work Order Parameters. The
/// command CreateCatalogueParameter is called for each process Parameter.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateAndAssociateProcessParametersToWorkMaster
    : AppCommandBase<CreateAndAssociateProcessParametersToWorkMaster, CreateAndAssociateProcessParametersToWorkMaster.Request, CreateAndAssociateProcessParametersToWorkMaster.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateAndAssociateProcessParametersToWorkMaster(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateAndAssociateProcessParametersToWorkMaster.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="parameterNId">
        /// The natural identifier of the parameter. Maximum length: 255
        /// </param>
        /// <param name="workMasterId">
        /// The identifier of the Work Master.
        /// </param>
        public Request(string parameterNId, Guid workMasterId)
        {
            ArgumentNullException.ThrowIfNull(parameterNId);

            ParameterNId = parameterNId;
            WorkMasterId = workMasterId;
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
        /// The natural identifier of the Unit of Measure used to express the parameter target value.. Maximum
        /// length: 255
        /// </summary>
        public string? ParameterUoMNId { get; init; }

        /// <summary>
        /// The identifier of the Work Master.
        /// </summary>
        public Guid WorkMasterId { get; }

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
        /// Lowest limit of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterLimitLow { get; init; }

        /// <summary>
        /// Highest limit of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterLimitHigh { get; init; }

        /// <summary>
        /// Lowest tolerance of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterToleranceLow { get; init; }

        /// <summary>
        /// Highest tolerance of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterToleranceHigh { get; init; }

        /// <summary>
        /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced
        /// to generate Production History Record.
        /// </summary>
        public bool? TraceChangeDetails { get; init; }
    }

    /// <summary>
    /// The result returned by CreateAndAssociateProcessParametersToWorkMaster.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The identifier of the parameter that has been created.
        /// </summary>
        public Guid? ParameterId { get; init; }
    }
}
