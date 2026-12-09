namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// This command enables / disables re-editing the Steps in a Work Instruction.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class SetReEdit
    : AppCommandBase<SetReEdit, SetReEdit.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetReEdit(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetReEdit.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the WorkInstruction.
        /// </param>
        /// <param name="isReEditEnabled">
        /// Value to set as the status for denoting the possibility to re-edit the Work Instruction Step.
        /// </param>
        public Request(Guid id, bool isReEditEnabled)
        {
            Id = id;
            IsReEditEnabled = isReEditEnabled;
        }

        /// <summary>
        /// The Opcenter IdFlag0 input field.
        /// </summary>
        public bool? IdFlag0 { get; init; }

        /// <summary>
        /// The primary key identifier of the WorkInstruction.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Opcenter IsReEditEnabledFlag0 input field.
        /// </summary>
        public bool? IsReEditEnabledFlag0 { get; init; }

        /// <summary>
        /// Value to set as the status for denoting the possibility to re-edit the Work Instruction Step.
        /// </summary>
        public bool IsReEditEnabled { get; }
    }
}
