namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates a Visual Characteristic Specification.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateVisualCharacteristicSpecification
    : AppCommandBase<CreateVisualCharacteristicSpecification, CreateVisualCharacteristicSpecification.Request, CreateVisualCharacteristicSpecification.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateVisualCharacteristicSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateVisualCharacteristicSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// Natural Identifier of the Visual Characteristic Specification. Maximum length: 255
        /// </param>
        /// <param name="criticality">
        /// Criticality of the Visual Characteristic Specification. Maximum length: 255
        /// </param>
        /// <param name="context">
        /// Context of the Visual Characteristic Specification.
        /// </param>
        /// <param name="uId">
        /// Unique Identifier of the Visual Characteristic Specification. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// Revision of the Visual Characteristic Specification. Maximum length: 128.
        /// </param>
        public Request(
            string nId,
            string criticality,
            Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicContext context,
            string uId,
            string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(criticality);
            ArgumentNullException.ThrowIfNull(uId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Criticality = criticality;
            Context = context;
            UId = uId;
            Revision = revision;
        }

        /// <summary>
        /// Natural Identifier of the Visual Characteristic Specification. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Name of the Visual Characteristic Specification. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Criticality of the Visual Characteristic Specification. Maximum length: 255
        /// </summary>
        public string Criticality { get; }

        /// <summary>
        /// Context of the Visual Characteristic Specification.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicContext Context { get; }

        /// <summary>
        /// Unique Identifier of the Visual Characteristic Specification. Maximum length: 255
        /// </summary>
        public string UId { get; }

        /// <summary>
        /// Description of the Visual Characteristic Specification. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Revision of the Visual Characteristic Specification. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The visual characteristic sketch Maximum length: 1048576
        /// </summary>
        public byte[]? Sketch { get; init; }

        /// <summary>
        /// The number of rows in whch the sketch is divided for
        /// </summary>
        public int? SketchRows { get; init; }

        /// <summary>
        /// The number of columns in whch the sketch is divided for
        /// </summary>
        public int? SketchColumns { get; init; }

        /// <summary>
        /// The sketch mime type Maximum length: 255
        /// </summary>
        public string? SketchMimeType { get; init; }

        /// <summary>
        /// The sketch name Maximum length: 255
        /// </summary>
        public string? SketchName { get; init; }
    }

    /// <summary>
    /// The result returned by CreateVisualCharacteristicSpecification.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Visual Characteristic Specification.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
