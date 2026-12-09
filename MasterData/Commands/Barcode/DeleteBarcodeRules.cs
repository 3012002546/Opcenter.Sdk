namespace Opcenter.Sdk.MasterData.Commands.Barcode;

/// <summary>
/// Deletes all the selected Barcode Rules.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class DeleteBarcodeRules
    : AppCommandBase<DeleteBarcodeRules, DeleteBarcodeRules.Request, DeleteBarcodeRules.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteBarcodeRules(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteBarcodeRules.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The Opcenter Ids input field.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The Opcenter Ids input field.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteBarcodeRules.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The Opcenter DeleteRuleIds output field.
        /// </summary>
        public List<Guid>? DeleteRuleIds { get; init; }

        /// <summary>
        /// The Opcenter NotDeleteRuleIds output field.
        /// </summary>
        public List<Guid>? NotDeleteRuleIds { get; init; }
    }
}
