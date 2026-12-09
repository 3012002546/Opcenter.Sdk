namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Command to delete a Schedule.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class DeleteSchedule
    : AppCommandBase<DeleteSchedule, DeleteSchedule.Request, DeleteSchedule.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteSchedule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteSchedule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Schedule to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Schedule to be deleted.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by DeleteSchedule.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Rule.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
