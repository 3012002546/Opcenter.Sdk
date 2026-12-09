namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Updates the given Step Template. The command checks if the given Step Template Id exists, if not error
/// -12300 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class UpdateStepTemplate
    : AppCommandBase<UpdateStepTemplate, UpdateStepTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateStepTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateStepTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The unique key identifier of the Step Template.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The unique key identifier of the Step Template.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the Step Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the Step Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The type of user interface that will be displayed for rendering the Step Template at runtime.
        /// Maximum length: 255
        /// </summary>
        public string? UIType { get; init; }

        /// <summary>
        /// The reference to the user interface that will be displayed for rendering the Step Template at
        /// runtime. Maximum length: 255
        /// </summary>
        public string? UISource { get; init; }

        /// <summary>
        /// The Argument used for Search and Select. Maximum length: 255
        /// </summary>
        public string? Argument { get; init; }
    }
}
