namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Updates the Design of an existing Process Definition.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class SetProcessDefinitionDesign
    : AppCommandBase<SetProcessDefinitionDesign, SetProcessDefinitionDesign.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetProcessDefinitionDesign(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetProcessDefinitionDesign.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Definition to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value Business Model Process Notation in XML format. Maximum length: 2147483647
        /// </summary>
        public string? Model { get; init; }
    }
}
