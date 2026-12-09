namespace Opcenter.Sdk.MasterData.Commands.Barcode;

/// <summary>
/// Updates a Barcode rule part.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class UpdateBarcodeRulePart
    : AppCommandBase<UpdateBarcodeRulePart, UpdateBarcodeRulePart.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateBarcodeRulePart(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateBarcodeRulePart.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Barcode rule part to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Barcode rule part to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Barcode rule part. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Barcode rule part. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Represents the entire Expression applied to the Barcode rule parts. Maximum length: 255
        /// </summary>
        public string? Expression { get; init; }

        /// <summary>
        /// Represents the suffix of the Barcode rule part. Maximum length: 255
        /// </summary>
        public string? Suffix { get; init; }

        /// <summary>
        /// Represents the prefix of the Barcode rule part. Maximum length: 255
        /// </summary>
        public string? Prefix { get; init; }

        /// <summary>
        /// Represents the natural identifier of the Barcode item type. Maximum length: 255
        /// </summary>
        public string? BarcodeItemTypeNId { get; init; }
    }
}
