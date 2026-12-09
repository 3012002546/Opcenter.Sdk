namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// This command will update the cleaning condition.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class UpdateCleaningCondition
    : AppCommandBase<UpdateCleaningCondition, UpdateCleaningCondition.Request, UpdateCleaningCondition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateCleaningCondition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateCleaningCondition.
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

        /// <summary>
        /// Name of the CleaningCondition to be Updated Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the CleaningCondition to be Updated Maximum length: 512
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Expression of the CleaningCondition to be updated. Maximum length: 1024
        /// </summary>
        public string? Expression { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateCleaningCondition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Rule.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
