using Opcenter.Sdk.OperationalData.Entitys.Types.BRC_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.Barcode;

/// <summary>
/// Creates one or more records of the ValidationCheckHistory entity.
/// </summary>
[OpcenterApp(OpcenterApps.Barcode)]
public sealed class CreateValidationCheckHistory
    : AppCommandBase<CreateValidationCheckHistory, CreateValidationCheckHistory.Request, CreateValidationCheckHistory.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateValidationCheckHistory(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateValidationCheckHistory.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="validationCheckHistoryParameterType">
        /// Set of values representing the validation of each rule applied to the Barcode.
        /// </param>
        /// <param name="barcodeHistoryId">
        /// Represents the primary key identifier related to the Barcode history.
        /// </param>
        public Request(
            List<Opcenter.Sdk.OperationalData.Entitys.Types.BRC_OP.Contracts.ValidationCheckHistoryParameterType> validationCheckHistoryParameterType,
            Guid barcodeHistoryId)
        {
            ArgumentNullException.ThrowIfNull(validationCheckHistoryParameterType);

            ValidationCheckHistoryParameterType = validationCheckHistoryParameterType;
            BarcodeHistoryId = barcodeHistoryId;
        }

        /// <summary>
        /// Set of values representing the validation of each rule applied to the Barcode.
        /// </summary>
        public List<ValidationCheckHistoryParameterType> ValidationCheckHistoryParameterType { get; }

        /// <summary>
        /// Represents the primary key identifier related to the Barcode history.
        /// </summary>
        public Guid BarcodeHistoryId { get; }
    }

    /// <summary>
    /// The result returned by CreateValidationCheckHistory.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Validation Check History.
        /// </summary>
        public List<Guid>? ValidationCheckHistoryId { get; init; }
    }
}
