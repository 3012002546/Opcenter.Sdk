namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Copies a Material revision.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class CopyMaterialRevision
    : AppCommandBase<CopyMaterialRevision, CopyMaterialRevision.Request, CopyMaterialRevision.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyMaterialRevision(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyMaterialRevision.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="sourceNId">
        /// The natural key identifier of the source Material. Maximum length: 255
        /// </param>
        /// <param name="sourceRevision">
        /// The revision of the source Material. Maximum length: 128.
        /// </param>
        /// <param name="targetNId">
        /// The natural key identifier of the new Material. Maximum length: 255
        /// </param>
        /// <param name="targetRevision">
        /// The revision of the new Material. Maximum length: 128.
        /// </param>
        public Request(string sourceNId, string sourceRevision, string targetNId, string targetRevision)
        {
            ArgumentNullException.ThrowIfNull(sourceNId);
            ArgumentNullException.ThrowIfNull(sourceRevision);
            ArgumentNullException.ThrowIfNull(targetNId);
            ArgumentNullException.ThrowIfNull(targetRevision);

            SourceNId = sourceNId;
            SourceRevision = sourceRevision;
            TargetNId = targetNId;
            TargetRevision = targetRevision;
        }

        /// <summary>
        /// The natural key identifier of the source Material. Maximum length: 255
        /// </summary>
        public string SourceNId { get; }

        /// <summary>
        /// The revision of the source Material. Maximum length: 128.
        /// </summary>
        public string SourceRevision { get; }

        /// <summary>
        /// The unique identifier of the source Material. Maximum length: 384
        /// </summary>
        public string? SourceUId { get; init; }

        /// <summary>
        /// The natural key identifier of the new Material. Maximum length: 255
        /// </summary>
        public string TargetNId { get; }

        /// <summary>
        /// The revision of the new Material. Maximum length: 128.
        /// </summary>
        public string TargetRevision { get; }

        /// <summary>
        /// The unique identifier of the new Material. Maximum length: 384
        /// </summary>
        public string? TargetUId { get; init; }
    }

    /// <summary>
    /// The result returned by CopyMaterialRevision.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Material revision.
        /// </summary>
        public Guid? MaterialId { get; init; }
    }
}
