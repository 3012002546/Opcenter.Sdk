namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Updates the value of a process parameter of a Work Order Header.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class UpdateProcessParameterToWorkOrderHeader
    : AppCommandBase<UpdateProcessParameterToWorkOrderHeader, UpdateProcessParameterToWorkOrderHeader.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateProcessParameterToWorkOrderHeader(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateProcessParameterToWorkOrderHeader.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The identifier of the process parameter of the Work Order Header that has to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The identifier of the process parameter of the Work Order Header that has to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The new value to be assigned to the process parameter. Maximum length: 255
        /// </summary>
        public string? ParameterValue { get; init; }

        /// <summary>
        /// Lowest Limit of the Parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterLimitLow { get; init; }

        /// <summary>
        /// Highest Limit of the Parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterLimitHigh { get; init; }

        /// <summary>
        /// Lowest Tolerance of the Parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterToleranceLow { get; init; }

        /// <summary>
        /// Highest Tolerance of the Parameter value. Maximum length: 255
        /// </summary>
        public string? ParameterToleranceHigh { get; init; }

        /// <summary>
        /// The Actual value of the process Parameter, i.e. the value that was actually used during the
        /// process execution. Maximum length: 255
        /// </summary>
        public string? ParameterActualValue { get; init; }
    }
}
