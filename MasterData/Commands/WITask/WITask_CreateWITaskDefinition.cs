namespace Opcenter.Sdk.MasterData.Commands.WITask;

/// <summary>
/// Creates a Task Definition of type Work Instruction Task.
/// </summary>
[OpcenterApp(OpcenterApps.WITask)]
public sealed class WITask_CreateWITaskDefinition
    : AppCommandBase<WITask_CreateWITaskDefinition, WITask_CreateWITaskDefinition.Request, WITask_CreateWITaskDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public WITask_CreateWITaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for WITask_CreateWITaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Task Definition. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the Task Definition. Maximum length: 128.
        /// </param>
        /// <param name="workInstructionDefinitionNId">
        /// The natural key identifier of the Work Instruction Definition on which Task Definition is based.
        /// Maximum length: 255
        /// </param>
        /// <param name="workInstructionDefinitionRevision">
        /// The revision of the Work Instruction Definition on which Task Definition is based. Maximum length:
        /// 128.
        /// </param>
        public Request(
            string nId,
            string revision,
            string workInstructionDefinitionNId,
            string workInstructionDefinitionRevision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);
            ArgumentNullException.ThrowIfNull(workInstructionDefinitionNId);
            ArgumentNullException.ThrowIfNull(workInstructionDefinitionRevision);

            NId = nId;
            Revision = revision;
            WorkInstructionDefinitionNId = workInstructionDefinitionNId;
            WorkInstructionDefinitionRevision = workInstructionDefinitionRevision;
        }

        /// <summary>
        /// The natural key identifier of the Task Definition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The revision of the Task Definition. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The name assigned to the Task Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Task Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Instruction Definition on which Task Definition is based.
        /// Maximum length: 255
        /// </summary>
        public string WorkInstructionDefinitionNId { get; }

        /// <summary>
        /// The revision of the Work Instruction Definition on which Task Definition is based. Maximum length:
        /// 128.
        /// </summary>
        public string WorkInstructionDefinitionRevision { get; }
    }

    /// <summary>
    /// The result returned by WITask_CreateWITaskDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the newly created Task Definition.
        /// </summary>
        public Guid? TaskDefinitionId { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
