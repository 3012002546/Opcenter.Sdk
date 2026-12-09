namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Updates the Characteristic Specification.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateAttributiveCharacteristicSpecification
    : AppCommandBase<UpdateAttributiveCharacteristicSpecification, UpdateAttributiveCharacteristicSpecification.Request, UpdateAttributiveCharacteristicSpecification.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateAttributiveCharacteristicSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateAttributiveCharacteristicSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// Identifier of the Attributive Characteristic Specification to update.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// Name of the Characteristic Specification Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Characteristic Specification Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Context of the Characteristic Specification.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicContext? Context { get; init; }

        /// <summary>
        /// Criticality of the Characteristic Specification. Maximum length: 255
        /// </summary>
        public string? Criticality { get; init; }

        /// <summary>
        /// Description of the Not Ok condition. Maximum length: 255
        /// </summary>
        public string? NOKDescription { get; init; }

        /// <summary>
        /// Description of OK condition. Maximum length: 255
        /// </summary>
        public string? OKDescription { get; init; }

        /// <summary>
        /// Identifier of the Attributive Characteristic Specification to update.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// List of Characteristic Failure Association to be added to the Characteristic Specification.
        /// </summary>
        public List<global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicFailureAssociation>? FailureAssociations { get; init; }
    }

    /// <summary>
    /// The result returned by UpdateAttributiveCharacteristicSpecification.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Characteristic Failure Associations.
        /// </summary>
        public List<Guid>? FailureAssociationIds { get; init; }
    }
}
