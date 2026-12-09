namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Deletes a Rule.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class DeleteRule
    : AppCommandBase<DeleteRule, DeleteRule.Request, DeleteRule.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Rule to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Rule to be deleted.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by DeleteRule.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the deleted Rule.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
