using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Updates an existing Work Instruction Template Parameter.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UpdateWorkInstructionTemplateParameter
    : AppCommandBase<UpdateWorkInstructionTemplateParameter, UpdateWorkInstructionTemplateParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateWorkInstructionTemplateParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateWorkInstructionTemplateParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Work Instruction Template Parameter to be updated.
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
        /// The primary key identifier of the Work Instruction Template Parameter to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The value of the Work Instruction Template Parameter. Maximum length: 255
        /// </summary>
        public string? ParameterValue { get; init; }

        /// <summary>
        /// The type of the Work Instruction Template Parameter.
        /// </summary>
        public SupportedTypes? ParameterType { get; init; }

        /// <summary>
        /// Indicates the parameter direction. The possible values are: 0 = input/output 1 = input 2 = output
        /// </summary>
        public global::Opcenter.Sdk.MasterData.Entitys.Types.WI_MS.Contracts.WorkInstructionDefinitionParameterDirection? Direction { get; init; }

        /// <summary>
        /// Defines if at runtime the value of the parameter can be modified (False) or not (True).
        /// </summary>
        public bool? IsReadOnly { get; init; }

        /// <summary>
        /// The UoM of the parameter when it represents a quantity. Maximum length: 255
        /// </summary>
        public string? ParameterUoMNId { get; init; }
    }
}
