namespace Opcenter.Sdk.OperationalData.Commands.SistarTask;

/// <summary>
/// Changes the status of the Task whose identifier is passed as input of the command, with a value
/// corresponding the the status of the underlying batch. The command performs the following checks:
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class ChangeSistarTaskStatus
    : AppCommandBase<ChangeSistarTaskStatus, ChangeSistarTaskStatus.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ChangeSistarTaskStatus(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ChangeSistarTaskStatus.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task.
        /// </param>
        /// <param name="batchStatus">
        /// The value of the Status of the Batch in the automation system. Maximum length: Max
        /// </param>
        /// <param name="forceStatus">
        /// TRUE if the status of the Task should be forced regardless if a transition exists from the Task
        /// actual Status to the target Status; FALSE otherwise.
        /// </param>
        public Request(Guid id, string batchStatus, bool forceStatus)
        {
            ArgumentNullException.ThrowIfNull(batchStatus);

            Id = id;
            BatchStatus = batchStatus;
            ForceStatus = forceStatus;
        }

        /// <summary>
        /// The primary key identifier of the Task.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value of the Status of the Batch in the automation system. Maximum length: Max
        /// </summary>
        public string BatchStatus { get; }

        /// <summary>
        /// TRUE if the status of the Task should be forced regardless if a transition exists from the Task
        /// actual Status to the target Status; FALSE otherwise.
        /// </summary>
        public bool ForceStatus { get; }
    }
}
