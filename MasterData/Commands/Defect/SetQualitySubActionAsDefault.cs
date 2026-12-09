namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Calls the SetQualitySubActionAsDefault public command in the Defect App.
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class SetQualitySubActionAsDefault
    : AppCommandBase<SetQualitySubActionAsDefault, SetQualitySubActionAsDefault.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetQualitySubActionAsDefault(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetQualitySubActionAsDefault.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// -
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid Id { get; }
    }
}
