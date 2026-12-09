namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Sets the Label Template as default for its Label Type parent.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class SetDefaultLabelTemplate
    : AppCommandBase<SetDefaultLabelTemplate, SetDefaultLabelTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetDefaultLabelTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetDefaultLabelTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="labelTemplateId">
        /// The primary key identifier of the Label Template to be set as default for its Label Type parent.
        /// </param>
        public Request(Guid labelTemplateId)
        {
            LabelTemplateId = labelTemplateId;
        }

        /// <summary>
        /// The primary key identifier of the Label Template to be set as default for its Label Type parent.
        /// </summary>
        public Guid LabelTemplateId { get; }
    }
}
