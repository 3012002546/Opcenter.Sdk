namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Creates and starts a work process for an entity. Checks that the process definition exists for the given
/// revision, that the revision is set as current, and that the process definition is set as executable.
/// Errors raised: 11200 if not executable, 10889 if revision is undefined and there is no current revision,
/// 10895 if no process definition exists with the given revision.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class StartNewWorkProcessFromEntity
    : AppCommandBase<StartNewWorkProcessFromEntity, StartNewWorkProcessFromEntity.Request, StartNewWorkProcessFromEntity.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public StartNewWorkProcessFromEntity(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for StartNewWorkProcessFromEntity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="triggeringEntityNId">
        /// The natural key identifier of the entity. Maximum length: 255
        /// </param>
        /// <param name="triggeringEntityType">
        /// The type of the entity. Maximum length: 255
        /// </param>
        /// <param name="processDefinitionNId">
        /// The natural key identifier of the process definition. Maximum length: 255
        /// </param>
        public Request(string triggeringEntityNId, string triggeringEntityType, string processDefinitionNId)
        {
            ArgumentNullException.ThrowIfNull(triggeringEntityNId);
            ArgumentNullException.ThrowIfNull(triggeringEntityType);
            ArgumentNullException.ThrowIfNull(processDefinitionNId);

            TriggeringEntityNId = triggeringEntityNId;
            TriggeringEntityType = triggeringEntityType;
            ProcessDefinitionNId = processDefinitionNId;
        }

        /// <summary>
        /// The natural key identifier of the entity. Maximum length: 255
        /// </summary>
        public string TriggeringEntityNId { get; }

        /// <summary>
        /// The revision of the entity. Maximum length: 128.
        /// </summary>
        public string? TriggeringEntityRevision { get; init; }

        /// <summary>
        /// The type of the entity. Maximum length: 255
        /// </summary>
        public string TriggeringEntityType { get; }

        /// <summary>
        /// The natural key identifier of the process definition. Maximum length: 255
        /// </summary>
        public string ProcessDefinitionNId { get; }

        /// <summary>
        /// The revision of the process definition. Maximum length: 128.
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// The natural key identifier of the equipment associated to the entity. Maximum length: 255
        /// </summary>
        public string? TriggeringEntityEquipmentNId { get; init; }
    }

    /// <summary>
    /// The result returned by StartNewWorkProcessFromEntity.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The natural key identifier of the created work process. Maximum length: 255
        /// </summary>
        public string? WorkProcessNId { get; init; }
    }
}
