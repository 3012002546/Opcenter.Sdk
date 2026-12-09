namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Updates an existing GeneralQualityaction
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class UpdateGeneralQualityAction
    : AppCommandBase<UpdateGeneralQualityAction, UpdateGeneralQualityAction.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateGeneralQualityAction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateGeneralQualityAction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the GeneralQualityAction to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The name assigned to the GeneralQualityAction Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the GeneralQualityAction Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The primary key identifier of the GeneralQualityAction to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// DueDate for the QualityAction. For Future use
        /// </summary>
        public DateTimeOffset? DueDate { get; init; }
    }
}
