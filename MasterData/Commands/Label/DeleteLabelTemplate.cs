namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Deletes a Label Template.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class DeleteLabelTemplate
    : AppCommandBase<DeleteLabelTemplate, DeleteLabelTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteLabelTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteLabelTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Label Template to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Label Template to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
