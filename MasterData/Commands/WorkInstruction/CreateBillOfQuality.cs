namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates the Bill of Quality (also known as Inspection Master Plan).
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateBillOfQuality
    : AppCommandBase<CreateBillOfQuality, CreateBillOfQuality.Request, CreateBillOfQuality.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateBillOfQuality(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateBillOfQuality.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// Natural Identifier of BillOfQuality. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// Revision of BillOfQuality. Maximum length: 255
        /// </param>
        public Request(string nId, string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
        }

        /// <summary>
        /// Natural Identifier of BillOfQuality. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// Name of BillOfQuality. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Description of BillOfQuality. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Revision of BillOfQuality. Maximum length: 255
        /// </summary>
        public string Revision { get; }
    }

    /// <summary>
    /// The result returned by CreateBillOfQuality.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Id of BillOfQuality.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
