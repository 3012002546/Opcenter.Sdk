namespace Opcenter.Sdk.MasterData.Commands.Barcode;

/// <summary>
/// Updates a Barcode rule.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class UpdateBarcodeRule
    : AppCommandBase<UpdateBarcodeRule, UpdateBarcodeRule.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateBarcodeRule(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateBarcodeRule.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Barcode rule to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Barcode rule to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name assigned to the Barcode rule. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Barcode rule. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }
}
