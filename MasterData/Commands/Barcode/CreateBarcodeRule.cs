namespace Opcenter.Sdk.MasterData.Commands.Barcode;

/// <summary>
/// Creates a Barcode rule.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class CreateBarcodeRule
    : AppCommandBase<CreateBarcodeRule, CreateBarcodeRule.Request, CreateBarcodeRule.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBarcodeRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBarcodeRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Barcode rule. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Barcode rule. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Barcode rule. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Barcode rule. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateBarcodeRule.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the created Barcode rule.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
