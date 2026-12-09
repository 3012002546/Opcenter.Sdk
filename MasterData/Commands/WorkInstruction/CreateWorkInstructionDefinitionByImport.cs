namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Creates a Work Instruction Definition starting from an imported model in json format.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class CreateWorkInstructionDefinitionByImport
    : AppCommandBase<CreateWorkInstructionDefinitionByImport, CreateWorkInstructionDefinitionByImport.Request, CreateWorkInstructionDefinitionByImport.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateWorkInstructionDefinitionByImport(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateWorkInstructionDefinitionByImport.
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
        /// <param name="model">
        /// The detailed content in JSON format to create a new Work Instruction Definition. Maximum length:
        /// 2147483647
        /// </param>
        /// <param name="isOverwrite">
        /// Indicates whether the Work Instruction Definition should be overwritten, if it exists.
        /// </param>
        public Request(string nId, string revision, string model, bool isOverwrite)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);
            ArgumentNullException.ThrowIfNull(model);

            NId = nId;
            Revision = revision;
            Model = model;
            IsOverwrite = isOverwrite;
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
        /// The detailed content in JSON format to create a new Work Instruction Definition. Maximum length:
        /// 2147483647
        /// </summary>
        public string Model { get; }

        /// <summary>
        /// Indicates whether the Work Instruction Definition should be overwritten, if it exists.
        /// </summary>
        public bool IsOverwrite { get; }
    }

    /// <summary>
    /// The result returned by CreateWorkInstructionDefinitionByImport.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Work Instruction Definition.
        /// </summary>
        public Guid? WorkInstructionDefinitionId { get; init; }
    }
}
