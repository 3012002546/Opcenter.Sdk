namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Updates a Parameter Specification of the given Work Master Operation. Apart from Id, each input argument
/// is respective to one property of a Parameter Specification. The command only updates the properties of the
/// Parameter Specification given as input for which you pass a value. If you pass no value for an argument
/// (other than Id), the respective property of the Parameter Specification is unchanged by the command.
/// Checks if the given Id exists, otherwise it throws the error 10824. Checks if the Work Master Operation
/// associated to the given Work Master Operation Parameter Specification exists, otherwise it throws the
/// error 10300. Checks if the Work Master associated to the given Work Master Operation Parameter
/// Specification exists, otherwise it throws the error 10812. If it exists but it is locked, it throws the
/// error 10813. Checks if the given ParameterTargetValue, ParameterToleranceLow, ParameterToleranceHigh,
/// ParameterLimitLow, ParameterLimitHigh values are of the same type than the given ParameterType value,
/// otherwise it throws the error code 10835. If the given Process Definition is different from the Process
/// Definition defined in the Parameter Specification, the command checks:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateOperationParameterSpecification
    : AppCommandBase<UpdateOperationParameterSpecification, UpdateOperationParameterSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateOperationParameterSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateOperationParameterSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Work Master Operation Parameter Specification to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the Work Master Operation Parameter Specification to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new target value of the Work Master Operation Parameter Specification. Maximum length: 255
        /// </summary>
        public string? ParameterTargetValue { get; init; }

        /// <summary>
        /// Highest limit of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterLimitHigh { get; init; }

        /// <summary>
        /// Lowest limit of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterLimitLow { get; init; }

        /// <summary>
        /// Highest tolerance of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterToleranceHigh { get; init; }

        /// <summary>
        /// Lowest tolerance of the parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterToleranceLow { get; init; }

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
        /// Process Definition. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// Indicates that the current revision of the given Process Definition will be retrieved during
        /// runtime.� If set to true, any previous value of the property ProcessDefinitionRevision will be
        /// deleted.
        /// </summary>
        public bool? SetToUseCurrentRevisionOfProcessDefinition { get; init; }

        /// <summary>
        /// Specifies if the updates to the Parameters of Work Order or Work Order Operation, must be traced
        /// to generate Production History Record.
        /// </summary>
        public bool? TraceChangeDetails { get; init; }
    }
}
