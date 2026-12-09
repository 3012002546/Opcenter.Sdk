namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Updates the Visual Characteristic Specification.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateVisualCharacteristicSpecification
    : AppCommandBase<UpdateVisualCharacteristicSpecification, UpdateVisualCharacteristicSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateVisualCharacteristicSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateVisualCharacteristicSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// Identifier of the Visual Characteristic Specification to be updated.
        /// </param>
        /// <param name="markForDeletion">
        /// -
        /// </param>
        public Request(Guid id, bool markForDeletion)
        {
            Id = id;
            MarkForDeletion = markForDeletion;
        }

        /// <summary>
        /// Name of the Visual Characteristic Specification to be updated. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of the Visual Characteristic Specification to be updated. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Context of the Visual Characteristic Specification to be updated.
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts.CharacteristicContext? Context { get; init; }

        /// <summary>
        /// Criticality of the Visual Characteristic Specification to be updated. Maximum length: 255
        /// </summary>
        public string? Criticality { get; init; }

        /// <summary>
        /// Identifier of the Visual Characteristic Specification to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The number of rows in whch the sketch is divided for
        /// </summary>
        public int? SketchRows { get; init; }

        /// <summary>
        /// The number of columns in whch the sketch is divided for
        /// </summary>
        public int? SketchColumns { get; init; }

        /// <summary>
        /// The visual characteristic sketch Maximum length: 1048576
        /// </summary>
        public byte[]? Sketch { get; init; }

        /// <summary>
        /// The sketch mime type Maximum length: 255
        /// </summary>
        public string? SketchMimeType { get; init; }

        /// <summary>
        /// The sketch name Maximum length: 255
        /// </summary>
        public string? SketchName { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public Guid? SketchId { get; init; }

        /// <summary>
        /// -
        /// </summary>
        public bool MarkForDeletion { get; }
    }
}
