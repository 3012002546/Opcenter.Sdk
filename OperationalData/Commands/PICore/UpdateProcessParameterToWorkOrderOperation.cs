namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Updates the value of a Parameter Requirement of a Work Order Operation. If the Parameter Requirement is
/// linked to a Task Parameter, and the Task has not been activated yet, the Task Parameter value is updated
/// with the given argument ParameterValue. If the value of an input parameter is empty or null, the
/// respective property of the Parameter Requirement is not changed. Checks if:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateProcessParameterToWorkOrderOperation
    : AppCommandBase<UpdateProcessParameterToWorkOrderOperation, UpdateProcessParameterToWorkOrderOperation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateProcessParameterToWorkOrderOperation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateProcessParameterToWorkOrderOperation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the process parameter of the Work Order Operation that has to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the process parameter of the Work Order Operation that has to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The actual value of the process parameter, i.e. the value that was actually used during the
        /// process execution. Maximum length: 255
        /// </summary>
        public string? ParameterValue { get; init; }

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
        /// The new actual value of the process parameter. Maximum length: 255
        /// </summary>
        public string? ParameterActualValue { get; init; }
    }
}
