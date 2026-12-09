using Opcenter.Sdk.OperationalData.Entitys.Types.BRC_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.Barcode;

/// <summary>
/// Validates a Barcode. Returns, for each valid rule, the NId and a list of Item Type NIds with their values.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class ValidateBarcode
    : AppCommandBase<ValidateBarcode, ValidateBarcode.Request, ValidateBarcode.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ValidateBarcode(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ValidateBarcode.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="barcode">
        /// String representing the scanned Barcode. Maximum length: 2500
        /// </param>
        /// <param name="ruleNIdList">
        /// List of Rule natural identifiers to be verified against the Barcode.
        /// </param>
        public Request(string barcode, List<string> ruleNIdList)
        {
            ArgumentNullException.ThrowIfNull(barcode);
            ArgumentNullException.ThrowIfNull(ruleNIdList);

            Barcode = barcode;
            RuleNIdList = ruleNIdList;
        }

        /// <summary>
        /// String representing the scanned Barcode. Maximum length: 2500
        /// </summary>
        public string Barcode { get; }

        /// <summary>
        /// List of Rule natural identifiers to be verified against the Barcode.
        /// </summary>
        public List<string> RuleNIdList { get; }
    }

    /// <summary>
    /// The result returned by ValidateBarcode.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of rules matching the Barcode.
        /// </summary>
        public List<BarcodeValidationParameterType>? BarcodeValidationList { get; init; }

        /// <summary>
        /// The primary key identifier of the Barcode History.
        /// </summary>
        public Guid? BarcodeHistoryId { get; init; }
    }
}
