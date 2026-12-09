namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// It will delete multiple Work instruction Templates
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DeleteWorkInstructionTemplates
    : AppCommandBase<DeleteWorkInstructionTemplates, DeleteWorkInstructionTemplates.Request, DeleteWorkInstructionTemplates.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkInstructionTemplates(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkInstructionTemplates.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The Opcenter Ids input field.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteWorkInstructionTemplates.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedWorkInstrucionTemplateIds output field.
        /// </summary>
        public List<Guid>? DeletedWorkInstrucionTemplateIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedWorkInstructionTemplateIds output field.
        /// </summary>
        public List<Guid>? NotDeletedWorkInstructionTemplateIds { get; init; }
    }
}
