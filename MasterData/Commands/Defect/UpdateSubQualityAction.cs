namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Updates an existing SubQualityAction
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class UpdateSubQualityAction
    : AppCommandBase<UpdateSubQualityAction, UpdateSubQualityAction.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSubQualityAction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSubQualityAction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the SubQualityAction to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The name assigned to the SubQualityAction Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The primary key identifier of the SubQualityAction to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Additional information on the SubQualityAction Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }
}
