namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Updates the Target Value of a Work Master Header Parameter. The commands checks:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateWorkMasterHeaderParameter
    : AppCommandBase<UpdateWorkMasterHeaderParameter, UpdateWorkMasterHeaderParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkMasterHeaderParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkMasterHeaderParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the Work Master Header parameter.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the Work Master Header parameter.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The target value of the catalog parameter in the context of the specific Work Master Header.
        /// Maximum length: 255
        /// </summary>
        public string? ParameterTargetValue { get; init; }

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
}
