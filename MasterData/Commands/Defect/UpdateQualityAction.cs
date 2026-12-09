namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Updates an existing Qualityaction
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class UpdateQualityAction
    : AppCommandBase<UpdateQualityAction, UpdateQualityAction.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateQualityAction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateQualityAction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the QualityAction to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The name assigned to the QualityAction Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The primary key identifier of the QualityAction to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Additional information on the QualityAction Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// DueDate for the QualityAction. For Future use
        /// </summary>
        public DateTimeOffset? DueDate { get; init; }
    }
}
