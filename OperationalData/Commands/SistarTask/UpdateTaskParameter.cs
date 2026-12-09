namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Updates a Task Parameter.
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class UpdateTaskParameter
    : AppCommandBase<UpdateTaskParameter, UpdateTaskParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateTaskParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateTaskParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Parameter to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Task Parameter to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value of the Parameter. Maximum length: 512
        /// </summary>
        public string? ParameterValue { get; init; }

        /// <summary>
        /// The UoM of the parameter when it represents a quantity. Maximum length: 255
        /// </summary>
        public string? ParameterUoMNId { get; init; }
    }
}
