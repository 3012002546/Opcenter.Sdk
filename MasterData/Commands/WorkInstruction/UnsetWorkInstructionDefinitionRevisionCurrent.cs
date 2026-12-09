namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Removes the setting as Current from a Work Instruction Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UnsetWorkInstructionDefinitionRevisionCurrent
    : AppCommandBase<UnsetWorkInstructionDefinitionRevisionCurrent, UnsetWorkInstructionDefinitionRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetWorkInstructionDefinitionRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetWorkInstructionDefinitionRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Definition for which the IsCurrent flag has to
        /// be unset.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Work Instruction Definition for which the IsCurrent flag has to
        /// be unset.
        /// </summary>
        public Guid Id { get; }
    }
}
