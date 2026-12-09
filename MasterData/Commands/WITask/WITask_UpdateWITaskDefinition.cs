namespace Opcenter.Sdk.MasterData.Commands.WITask;

/// <summary>
/// Updates a Task Definition of WorkInstructionTask type.
/// </summary>
[OpcenterApp(OpcenterApps.WITask)]
public sealed class WITask_UpdateWITaskDefinition
    : AppCommandBase<WITask_UpdateWITaskDefinition, WITask_UpdateWITaskDefinition.Request, WITask_UpdateWITaskDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public WITask_UpdateWITaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for WITask_UpdateWITaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Task Definition to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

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
        public string? WorkInstructionDefinitionNId { get; init; }

        /// <summary>
        /// The revision of the Work Instruction Definition on which Task Definition is based. Maximum length:
        /// 255
        /// </summary>
        public string? WorkInstructionDefinitionRevision { get; init; }

        /// <summary>
        /// The primary key identifier of the Task Definition to be updated.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// The result returned by WITask_UpdateWITaskDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
