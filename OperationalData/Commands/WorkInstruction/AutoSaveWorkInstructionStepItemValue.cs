namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// This command saves the value of the Work Instruction Step Item.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class AutoSaveWorkInstructionStepItemValue
    : AppCommandBase<AutoSaveWorkInstructionStepItemValue, AutoSaveWorkInstructionStepItemValue.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AutoSaveWorkInstructionStepItemValue(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AutoSaveWorkInstructionStepItemValue.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="itemId">
        /// The unique identifier for the Work Instruction Step Item.
        /// </param>
        public Request(Guid itemId)
        {
            ItemId = itemId;
        }

        /// <summary>
        /// The value for the Work Instruction Step Item. Maximum length: 2147483647
        /// </summary>
        public string? ItemValue { get; init; }

        /// <summary>
        /// The Opcenter ItemIdFlag0 input field.
        /// </summary>
        public bool? ItemIdFlag0 { get; init; }

        /// <summary>
        /// The unique identifier for the Work Instruction Step Item.
        /// </summary>
        public Guid ItemId { get; }
    }
}
