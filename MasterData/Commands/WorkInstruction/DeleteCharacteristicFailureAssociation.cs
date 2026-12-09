namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Deletes a list of Characteristic Failure Associations.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DeleteCharacteristicFailureAssociation
    : AppCommandBase<DeleteCharacteristicFailureAssociation, DeleteCharacteristicFailureAssociation.Request, DeleteCharacteristicFailureAssociation.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteCharacteristicFailureAssociation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteCharacteristicFailureAssociation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// Identifiers of the Characteristic Failure Associations to delete.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// Identifiers of the Characteristic Failure Associations to delete.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteCharacteristicFailureAssociation.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the not deleted Characteristic Failure Associations.
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
