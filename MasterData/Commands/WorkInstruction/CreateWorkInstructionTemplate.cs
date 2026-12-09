using Opcenter.Sdk.MasterData.Entitys.Types.WI_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates a new Work Instruction Template.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateWorkInstructionTemplate
    : AppCommandBase<CreateWorkInstructionTemplate, CreateWorkInstructionTemplate.Request, CreateWorkInstructionTemplate.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkInstructionTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkInstructionTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Work Instruction Template. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Work Instruction Template. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Work Instruction Template. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Instruction Template. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// Indicates if the Work Instruction Template is set as default
        /// </summary>
        public bool? IsDefault { get; init; }

        /// <summary>
        /// List of Parameters to be added to the Work Instruction Template.
        /// </summary>
        public List<WorkInstructionDefinitionParameterParameterType>? Parameters { get; init; }
    }

    /// <summary>
    /// The result returned by CreateWorkInstructionTemplate.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Work Instruction Template.
        /// </summary>
        public Guid? WorkInstructionTemplateId { get; init; }

        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }
    }
}
