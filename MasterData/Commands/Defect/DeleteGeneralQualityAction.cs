namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Deletes an existing GeneralQualityaction
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class DeleteGeneralQualityAction
    : AppCommandBase<DeleteGeneralQualityAction, DeleteGeneralQualityAction.Request, DeleteGeneralQualityAction.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteGeneralQualityAction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteGeneralQualityAction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// List of primary key identifiers of the GeneralQualityAction to be deleted.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// List of primary key identifiers of the GeneralQualityAction to be deleted.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteGeneralQualityAction.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of GeneralQualityAction not deleted
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
