namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Updates an existing Characteristic Failure Association.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateCharacteristicFailureAssociation
    : AppCommandBase<UpdateCharacteristicFailureAssociation, UpdateCharacteristicFailureAssociation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateCharacteristicFailureAssociation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateCharacteristicFailureAssociation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// Identifier of the Characteristic Failure Association to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// Name of the Characteristic Failure Association to be updated. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Characteristic Failure Association to be updated. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Identifier of the Characteristic Failure Association to be updated.
        /// </summary>
        public Guid Id { get; }
    }
}
