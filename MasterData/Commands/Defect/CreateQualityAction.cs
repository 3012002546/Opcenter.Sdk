namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Create a Quality Action
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class CreateQualityAction
    : AppCommandBase<CreateQualityAction, CreateQualityAction.Request, CreateQualityAction.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateQualityAction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateQualityAction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the QualityAction. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the QualityAction. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the QualityAction Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the QualityAction Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// DueDate for the QualityAction. For Future use
        /// </summary>
        public DateTimeOffset? DueDate { get; init; }

        /// <summary>
        /// The type of the QualityAction
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.DEF_MS.Contracts.QualityActionType? Type { get; init; }
    }

    /// <summary>
    /// The result returned by CreateQualityAction.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new QualityAction
        /// </summary>
        public Guid? Id { get; init; }
    }
}
