namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// Sets a Process Template as default.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class SetProcessTemplateAsDefault
    : AppCommandBase<SetProcessTemplateAsDefault, SetProcessTemplateAsDefault.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetProcessTemplateAsDefault(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetProcessTemplateAsDefault.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Template to be set as default.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Template to be set as default.
        /// </summary>
        public Guid Id { get; }
    }
}
