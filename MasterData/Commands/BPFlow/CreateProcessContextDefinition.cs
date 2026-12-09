namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Creates a Process Context Definition.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class CreateProcessContextDefinition
    : AppCommandBase<CreateProcessContextDefinition, CreateProcessContextDefinition.Request, CreateProcessContextDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateProcessContextDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateProcessContextDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Process Context Definition. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Process Context Definition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Process Context Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Process Context Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateProcessContextDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Process Context Definition.
        /// </summary>
        public Guid? ProcessContextDefinitionId { get; init; }
    }
}
