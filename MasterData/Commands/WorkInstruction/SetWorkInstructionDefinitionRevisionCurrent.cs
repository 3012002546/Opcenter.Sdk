namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Sets a Work Instruction Definition revision as the one to be used.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class SetWorkInstructionDefinitionRevisionCurrent
    : AppCommandBase<SetWorkInstructionDefinitionRevisionCurrent, SetWorkInstructionDefinitionRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetWorkInstructionDefinitionRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetWorkInstructionDefinitionRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Definition to be set as current.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction Definition to be set as current.
        /// </summary>
        public Guid Id { get; }
    }
}
