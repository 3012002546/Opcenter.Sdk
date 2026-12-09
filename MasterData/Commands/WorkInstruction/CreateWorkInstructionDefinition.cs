using Opcenter.Sdk.MasterData.Entitys.Types.WI_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates a new Work Instruction Definition.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateWorkInstructionDefinition
    : AppCommandBase<CreateWorkInstructionDefinition, CreateWorkInstructionDefinition.Request, CreateWorkInstructionDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkInstructionDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkInstructionDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Work Instruction Definition. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the Work Instruction Definition. Maximum length: 128.
        /// </param>
        /// <param name="useDefaultTemplate">
        /// Indicates if the default template has to be used in order to create the Work Instruction
        /// Definition.
        /// </param>
        public Request(string nId, string revision, bool useDefaultTemplate)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
            UseDefaultTemplate = useDefaultTemplate;
        }

        /// <summary>
        /// The natural key identifier of the Work Instruction Definition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The revision of the Work Instruction Definition. Maximum length: 128.
        /// </summary>
        public string Revision { get; }

        /// <summary>
        /// The name assigned to the Work Instruction Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Work Instruction Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural key identifier of the Work Instruction Template. Maximum length: 255
        /// </summary>
        public string? TemplateNId { get; init; }

        /// <summary>
        /// List of Parameters to be added to the Work Instruction Definition.
        /// </summary>
        public List<WorkInstructionDefinitionParameterParameterType>? Parameters { get; init; }

        /// <summary>
        /// Indicates if the default template has to be used in order to create the Work Instruction
        /// Definition.
        /// </summary>
        public bool UseDefaultTemplate { get; }
    }

    /// <summary>
    /// The result returned by CreateWorkInstructionDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the added Parameters.
        /// </summary>
        public List<Guid>? ParameterIds { get; init; }

        /// <summary>
        /// The primary key identifier of the new Work Instruction Definition.
        /// </summary>
        public Guid? WorkInstructionDefinitionId { get; init; }
    }
}
