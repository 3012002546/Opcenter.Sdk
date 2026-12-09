namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Calls the SetBatchParametersRequest command provided by SistarDriver Functional Block, to request the
/// update of the Batch Parameters Set Point using the values set in the Parameters of the Task set as input
/// of the command. The command performs the following checks:
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class SetBatchParameters
    : AppCommandBase<SetBatchParameters, SetBatchParameters.Request, SetBatchParameters.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetBatchParameters(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetBatchParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task.
        /// </param>
        /// <param name="parameterNIds">
        /// The list of Task Parameters natural key identifier, which correspond to the Batch Parameters whose
        /// Set Point must be updated.
        /// </param>
        public Request(Guid id, List<string> parameterNIds)
        {
            ArgumentNullException.ThrowIfNull(parameterNIds);

            Id = id;
            ParameterNIds = parameterNIds;
        }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The unique identifier of the Message which can be optionally used to send the request to change
        /// the status of the Batch. Maximum length: Max
        /// </summary>
        public string? MessageId { get; init; }

        /// <summary>
        /// The list of Task Parameters natural key identifier, which correspond to the Batch Parameters whose
        /// Set Point must be updated.
        /// </summary>
        public List<string> ParameterNIds { get; }
    }

    /// <summary>
    /// The result returned by SetBatchParameters.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// An optional message which notify about the result of the request. Maximum length: Max
        /// </summary>
        public string? RequestOutcome { get; init; }
    }
}
