namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Create a SubQualityAction
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class CreateSubQualityAction
    : AppCommandBase<CreateSubQualityAction, CreateSubQualityAction.Request, CreateSubQualityAction.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateSubQualityAction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateSubQualityAction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the SubQualityAction. Maximum length: 255
        /// </param>
        /// <param name="actionId">
        /// The primary key identifier of the parent QualityAction
        /// </param>
        public Request(string nId, Guid actionId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
            ActionId = actionId;
        }

        /// <summary>
        /// The natural key identifier of the SubQualityAction. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the SubQualityAction Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description assigned to the SubQualityAction Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The primary key identifier of the parent QualityAction
        /// </summary>
        public Guid ActionId { get; }
    }

    /// <summary>
    /// The result returned by CreateSubQualityAction.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new SubQualityAction
        /// </summary>
        public Guid? Id { get; init; }
    }
}
