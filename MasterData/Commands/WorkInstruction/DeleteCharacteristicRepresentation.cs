namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Deletes a list of Characteristic Representations.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DeleteCharacteristicRepresentation
    : AppCommandBase<DeleteCharacteristicRepresentation, DeleteCharacteristicRepresentation.Request, DeleteCharacteristicRepresentation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// Identifiers of the Characteristic Representations to delete.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// Identifiers of the Characteristic Representations to delete.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteCharacteristicRepresentation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the not deleted Characteristic Representations.
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
