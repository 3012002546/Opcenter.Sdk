namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates an Attributive Characteristic Specification.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateAttributiveCharacteristicSpecification
    : AppCommandBase<CreateAttributiveCharacteristicSpecification, CreateAttributiveCharacteristicSpecification.Request, CreateAttributiveCharacteristicSpecification.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateAttributiveCharacteristicSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateAttributiveCharacteristicSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// Natural Identifier of the Attributive Characteristic Specification. Maximum length: 255
        /// </param>
        /// <param name="criticality">
        /// Criticality of the Attributive Characteristic Specification. Maximum length: 255
        /// </param>
        /// <param name="context">
        /// Context of the Attributive Characteristic Specification.
        /// </param>
        /// <param name="uId">
        /// Unique Identifier of the Attributive Characteristic Specification. Maximum length: 255
        /// </param>
        /// <param name="nOKDescription">
        /// Description of the Not Ok Condition. Maximum length: 255
        /// </param>
        /// <param name="oKDescription">
        /// Description of the OK condition. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// Revision of the Attributive Characteristic Specification. Maximum length: 128.
        /// </param>
        public Request(
            string nId,
            string criticality,
            Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicContext context,
            string uId,
            string nOKDescription,
            string oKDescription,
            string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(criticality);
            ArgumentNullException.ThrowIfNull(uId);
            ArgumentNullException.ThrowIfNull(nOKDescription);
            ArgumentNullException.ThrowIfNull(oKDescription);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Criticality = criticality;
            Context = context;
            UId = uId;
            NOKDescription = nOKDescription;
            OKDescription = oKDescription;
            Revision = revision;
        }

        /// <summary>
        /// Natural Identifier of the Attributive Characteristic Specification. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Name of the Attributive Characteristic Specification. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Attributive Characteristic Specification. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Criticality of the Attributive Characteristic Specification. Maximum length: 255
        /// </summary>
        public string Criticality { get; }

        /// <summary>
        /// Context of the Attributive Characteristic Specification.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicContext Context { get; }

        /// <summary>
        /// Unique Identifier of the Attributive Characteristic Specification. Maximum length: 255
        /// </summary>
        public string UId { get; }

        /// <summary>
        /// Description of the Not Ok Condition. Maximum length: 255
        /// </summary>
        public string NOKDescription { get; }

        /// <summary>
        /// Description of the OK condition. Maximum length: 255
        /// </summary>
        public string OKDescription { get; }

        /// <summary>
        /// Revision of the Attributive Characteristic Specification. Maximum length: 128.
        /// </summary>
        public string Revision { get; }
    }

    /// <summary>
    /// The result returned by CreateAttributiveCharacteristicSpecification.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Attributive Characteristic Specification.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
