namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Updates the Design of an existing Process Definition in BPMN format starting from a JSON format.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class SetBPMNProcessDefinitionDesign
    : AppCommandBase<SetBPMNProcessDefinitionDesign, SetBPMNProcessDefinitionDesign.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetBPMNProcessDefinitionDesign(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetBPMNProcessDefinitionDesign.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The Opcenter Id input field.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The Opcenter Id input field.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Opcenter Model input field.
        /// </summary>
        public string? Model { get; init; }
    }
}
