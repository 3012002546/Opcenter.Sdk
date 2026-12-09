namespace Opcenter.Sdk.OperationalData.Commands.UDM;

/// <summary>
/// Set a Work Order Template as Default.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class SetWorkOrderTemplateAsDefault
    : AppCommandBase<SetWorkOrderTemplateAsDefault, SetWorkOrderTemplateAsDefault.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetWorkOrderTemplateAsDefault(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetWorkOrderTemplateAsDefault.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key of the Work Order Template.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key of the Work Order Template.
        /// </summary>
        public Guid Id { get; }
    }
}
