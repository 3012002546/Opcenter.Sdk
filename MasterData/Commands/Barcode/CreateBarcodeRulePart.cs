namespace Opcenter.Sdk.MasterData.Commands.Barcode;

/// <summary>
/// Creates a Barcode rule part.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class CreateBarcodeRulePart
    : AppCommandBase<CreateBarcodeRulePart, CreateBarcodeRulePart.Request, CreateBarcodeRulePart.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBarcodeRulePart(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBarcodeRulePart.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Barcode rule part. Maximum length: 255
        /// </param>
        /// <param name="barcodeRuleId">
        /// The primary key identifier of the Barcode Rule.
        /// </param>
        public Request(string nId, Guid barcodeRuleId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
            BarcodeRuleId = barcodeRuleId;
        }

        /// <summary>
        /// The natural key identifier of the Barcode rule part. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Barcode rule part. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Barcode rule part. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Represents the prefix of the Barcode rule part. Maximum length: 255
        /// </summary>
        public string? Prefix { get; init; }

        /// <summary>
        /// Represents the entire Expression applied to the Barcode rule parts. Maximum length: 255
        /// </summary>
        public string? Expression { get; init; }

        /// <summary>
        /// Represents the suffix of the Barcode rule part. Maximum length: 255
        /// </summary>
        public string? Suffix { get; init; }

        /// <summary>
        /// Represents the natural identifier related to the Barcode item type. Maximum length: 255
        /// </summary>
        public string? BarcodeItemTypeNId { get; init; }

        /// <summary>
        /// The primary key identifier of the Barcode Rule.
        /// </summary>
        public Guid BarcodeRuleId { get; }
    }

    /// <summary>
    /// The result returned by CreateBarcodeRulePart.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the created Barcode rule part.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
