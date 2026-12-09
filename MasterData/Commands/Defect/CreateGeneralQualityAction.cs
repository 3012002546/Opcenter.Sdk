namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Creates a new GeneralQualityaction
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class CreateGeneralQualityAction
    : AppCommandBase<CreateGeneralQualityAction, CreateGeneralQualityAction.Request, CreateGeneralQualityAction.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateGeneralQualityAction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateGeneralQualityAction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the GeneralQualityAction Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the GeneralQualityAction Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the GeneralQualityAction Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the GeneralQualityAction Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// DueDate for the QualityAction. For Future use
        /// </summary>
        public DateTimeOffset? DueDate { get; init; }
    }

    /// <summary>
    /// The result returned by CreateGeneralQualityAction.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new GeneralQualityAction
        /// </summary>
        public Guid? Id { get; init; }
    }
}
