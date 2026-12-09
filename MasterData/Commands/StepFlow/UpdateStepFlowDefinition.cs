namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Updates the selected Step Flow Definition. The command checks if the given Step Flow Definition Id exists,
/// if not error -12300 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class UpdateStepFlowDefinition
    : AppCommandBase<UpdateStepFlowDefinition, UpdateStepFlowDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateStepFlowDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateStepFlowDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The unique key identifier of the Step Flow Definition.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The unique key identifier of the Step Flow Definition.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the Step Flow Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description of the Step Flow Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The type of the Step Flow Definition. Maximum length: 255
        /// </summary>
        public string? Type { get; init; }
    }
}
