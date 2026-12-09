namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Associates the specified Entity to a Process Definition.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class AssociateEntityWithProcessDefinition
    : AppCommandBase<AssociateEntityWithProcessDefinition, AssociateEntityWithProcessDefinition.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateEntityWithProcessDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateEntityWithProcessDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="associatedType">
        /// The type of the associated Entity. Maximum length: 255
        /// </param>
        /// <param name="entityNId">
        /// The natural key identifier of the associated Entity. Maximum length: 255
        /// </param>
        /// <param name="processDefinitionNId">
        /// The natural key identifier of the Process Defintion. Maximum length: 255
        /// </param>
        public Request(string associatedType, string entityNId, string processDefinitionNId)
        {
            ArgumentNullException.ThrowIfNull(associatedType);
            ArgumentNullException.ThrowIfNull(entityNId);
            ArgumentNullException.ThrowIfNull(processDefinitionNId);

            AssociatedType = associatedType;
            EntityNId = entityNId;
            ProcessDefinitionNId = processDefinitionNId;
        }

        /// <summary>
        /// The type of the associated Entity. Maximum length: 255
        /// </summary>
        public string AssociatedType { get; }

        /// <summary>
        /// The natural key identifier of the associated Entity. Maximum length: 255
        /// </summary>
        public string EntityNId { get; }

        /// <summary>
        /// The revision of the associated Entity. Maximum length: 128.
        /// </summary>
        public string? EntityRevision { get; init; }

        /// <summary>
        /// The natural key identifier of the Process Defintion. Maximum length: 255
        /// </summary>
        public string ProcessDefinitionNId { get; }

        /// <summary>
        /// The revision of the Process Defintion. Maximum length: 128.
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }
    }
}
