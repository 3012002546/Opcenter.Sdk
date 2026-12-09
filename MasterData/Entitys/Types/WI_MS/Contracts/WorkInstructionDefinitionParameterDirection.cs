namespace Opcenter.Sdk.MasterData.Entitys.Types.WI_MS.Contracts;

/// <summary>
/// Represents the possible Direction of a Work Instruction Template and/or Work Instruction Definition
/// Parameter.
/// </summary>
public enum WorkInstructionDefinitionParameterDirection
{
    /// <summary>
    /// Represents a Parameter that can be Input and Output.
    /// </summary>
    Input_Output,

    /// <summary>
    /// Represents an Input Parameter.
    /// </summary>
    Input,

    /// <summary>
    /// Represents an Output Parameter.
    /// </summary>
    Output
}
