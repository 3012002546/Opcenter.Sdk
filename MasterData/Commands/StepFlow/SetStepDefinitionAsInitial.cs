namespace Opcenter.Sdk.MasterData.Commands.StepFlow;

/// <summary>
/// Updates the given Step Definition to set its IsInitial propety to true. If another Step Definition already
/// is set as initial, it updates it to false. The command checks if the given Id exists, if not error -12300
/// is returned.
/// </summary>
[OpcenterApp(OpcenterApps.StepFlow)]
public sealed class SetStepDefinitionAsInitial
    : AppCommandBase<SetStepDefinitionAsInitial, SetStepDefinitionAsInitial.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetStepDefinitionAsInitial(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetStepDefinitionAsInitial.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The unique key identifier of the Step Definition to be set as initial.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The unique key identifier of the Step Definition to be set as initial.
        /// </summary>
        public Guid Id { get; }
    }
}
