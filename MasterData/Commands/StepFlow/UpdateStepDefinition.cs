namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Updates the selected StepDefinition. The command checks: -if the given Step Definition Id exists, if not
/// error -12300 is returned. -if the proposed Cancel Step Definition NId exists for the Step Flow Definition
/// of given Step Definition, if not error -12308 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class UpdateStepDefinition
    : AppCommandBase<UpdateStepDefinition, UpdateStepDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateStepDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateStepDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The unique key identifier of the Step Definition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The unique key identifier of the Step Definition.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the Step Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the Step Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// NId of the Step Definition toward which the user must be redirected when it wants to cancel the
        /// execution of the current Step Definition. Maximum length: 255
        /// </summary>
        public string? CancelStepDefinitionNId { get; init; }
    }
}
