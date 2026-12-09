namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Creates a new Step Template. The command checks if the given NId already exists, if so, error -12301 is
/// returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class CreateStepTemplate
    : AppCommandBase<CreateStepTemplate, CreateStepTemplate.Request, CreateStepTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateStepTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateStepTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the to-be-created Step Template. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the to-be-created Step Template. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the to-be-created Step Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the to-be-created Step Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The type of user interface that will be displayed for rendering the to-be-created Step Template at
        /// runtime. Maximum length: 255
        /// </summary>
        public string? UIType { get; init; }

        /// <summary>
        /// The reference to the user interface that will be displayed for rendering the to-be-created Step
        /// Template at runtime. Maximum length: 255
        /// </summary>
        public string? UISource { get; init; }

        /// <summary>
        /// The Argument used for Search and Select. Maximum length: 255
        /// </summary>
        public string? Argument { get; init; }
    }

    /// <summary>
    /// The result returned by CreateStepTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The unique key identifier of the Step Template.
        /// </summary>
        public Guid? StepTemplateId { get; init; }
    }
}
