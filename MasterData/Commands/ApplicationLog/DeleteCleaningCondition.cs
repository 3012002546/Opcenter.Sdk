namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Command to delete a Cleaning Condition.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class DeleteCleaningCondition
    : AppCommandBase<DeleteCleaningCondition, DeleteCleaningCondition.Request, DeleteCleaningCondition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteCleaningCondition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteCleaningCondition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Cleaning Condition to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Cleaning Condition to be deleted.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by DeleteCleaningCondition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Rule.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
