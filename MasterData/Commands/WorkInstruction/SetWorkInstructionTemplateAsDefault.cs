namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Sets a Work Instruction Template as the default Template to be used to create a Work Instruction
/// Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class SetWorkInstructionTemplateAsDefault
    : AppCommandBase<SetWorkInstructionTemplateAsDefault, SetWorkInstructionTemplateAsDefault.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetWorkInstructionTemplateAsDefault(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetWorkInstructionTemplateAsDefault.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Template to be set as default.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The Opcenter IdFlag0 input field.
        /// </summary>
        public bool? IdFlag0 { get; init; }

        /// <summary>
        /// The primary key identifier of the Work Instruction Template to be set as default.
        /// </summary>
        public Guid Id { get; }
    }
}
