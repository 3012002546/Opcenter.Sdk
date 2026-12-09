namespace Opcenter.Sdk.MasterData.Commands.Defect;

/// <summary>
/// Deletes an existing Qualityaction
/// </summary>
[OpcenterApp(OpcenterApps.Defect)]
public sealed class DeleteQualityAction
    : AppCommandBase<DeleteQualityAction, DeleteQualityAction.Request, DeleteQualityAction.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteQualityAction(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteQualityAction.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// List of primary key identifiers of QaulityAction to be deleted.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// List of primary key identifiers of QaulityAction to be deleted.
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DeleteQualityAction.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of QualityAction not deleted
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
