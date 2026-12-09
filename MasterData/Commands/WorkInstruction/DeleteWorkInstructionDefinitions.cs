namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// It Deletes selected work instruction definitions.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DeleteWorkInstructionDefinitions
    : AppCommandBase<DeleteWorkInstructionDefinitions, DeleteWorkInstructionDefinitions.Request, DeleteWorkInstructionDefinitions.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteWorkInstructionDefinitions(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteWorkInstructionDefinitions.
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
    /// The result returned by DeleteWorkInstructionDefinitions.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeletedWorkInstructionDefinitionIds output field.
        /// </summary>
        public List<Guid>? DeletedWorkInstructionDefinitionIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeletedWorkInstructionDefinitionIds output field.
        /// </summary>
        public List<Guid>? NotDeletedWorkInstructionDefinitionIds { get; init; }
    }
}
