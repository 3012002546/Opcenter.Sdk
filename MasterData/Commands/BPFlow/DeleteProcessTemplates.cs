namespace Opcenter.Sdk.MasterData.Commands.BPFlow;

/// <summary>
/// It deletes all the selected process templates
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class DeleteProcessTemplates
    : AppCommandBase<DeleteProcessTemplates, DeleteProcessTemplates.Request, DeleteProcessTemplates.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteProcessTemplates(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteProcessTemplates.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid>? Ids { get; init; }
    }

    /// <summary>
    /// The result returned by DeleteProcessTemplates.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedWorkProcessTemplateIds output field.
        /// </summary>
        public List<Guid>? DeletedWorkProcessTemplateIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedWorkProcessTemplateIds output field.
        /// </summary>
        public List<Guid>? NotDeletedWorkProcessTemplateIds { get; init; }
    }
}
