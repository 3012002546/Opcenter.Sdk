namespace Opcenter.Sdk.MasterData.Commands.Barcode;

/// <summary>
/// Updates the expression each time a rule part is edited or added.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class CalculateBarcodeRuleExpression
    : AppCommandBase<CalculateBarcodeRuleExpression, CalculateBarcodeRuleExpression.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CalculateBarcodeRuleExpression(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CalculateBarcodeRuleExpression.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="barcodeRuleId">
        /// The primary key identifier of the Barcode rule.
        /// </param>
        public Request(Guid barcodeRuleId)
        {
            BarcodeRuleId = barcodeRuleId;
        }

        /// <summary>
        /// The primary key identifier of the Barcode rule.
        /// </summary>
        public Guid BarcodeRuleId { get; }
    }
}
