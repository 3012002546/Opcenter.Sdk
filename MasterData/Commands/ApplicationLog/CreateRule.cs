namespace Opcenter.Sdk.MasterData.Commands.ApplicationLog;

/// <summary>
/// Creates a new Rule for application log maintenance configuration.
/// </summary>
[OpcenterApp(OpcenterApps.ApplicationLog)]
public sealed class CreateRule
    : AppCommandBase<CreateRule, CreateRule.Request, CreateRule.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Rule. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Rule. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Name assigned to the Rule. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Rule. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateRule.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the created Rule.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
