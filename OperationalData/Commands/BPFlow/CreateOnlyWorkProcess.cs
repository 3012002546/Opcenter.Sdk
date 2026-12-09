using Opcenter.Sdk.OperationalData.Entitys.Types.BPF_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// It only creates the work process and actualize the context user fields
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class CreateOnlyWorkProcess
    : AppCommandBase<CreateOnlyWorkProcess, CreateOnlyWorkProcess.Request, CreateOnlyWorkProcess.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateOnlyWorkProcess(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateOnlyWorkProcess.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="processDefinitionNId">
        /// The natural key identifier of the Process Definition. Maximum length: 255
        /// </param>
        /// <param name="nId">
        /// The natural key identifier of the new Work Process. Maximum length: 255
        /// </param>
        public Request(string processDefinitionNId, string nId)
        {
            ArgumentNullException.ThrowIfNull(processDefinitionNId);
            ArgumentNullException.ThrowIfNull(nId);

            ProcessDefinitionNId = processDefinitionNId;
            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Process Definition. Maximum length: 255
        /// </summary>
        public string ProcessDefinitionNId { get; }

        /// <summary>
        /// The revision of the Process Definition. Maximum length: 255
        /// </summary>
        public string? ProcessDefinitionRevision { get; init; }

        /// <summary>
        /// Represents the Context of the Process Definition
        /// </summary>
        public List<ContextUserFieldValueParameterType>? ContextUserFieldValues { get; init; }

        /// <summary>
        /// A unified identified for a chain of commands/events.
        /// </summary>
        public Guid? ChainId { get; init; }

        /// <summary>
        /// The natural key identifier of the new Work Process. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// A unified identified of the Work Process parent.
        /// </summary>
        public Guid? ParentWorkProcessId { get; init; }

        /// <summary>
        /// The name assigned to the Work Process. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The description assigned to the Work Process. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateOnlyWorkProcess.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Work Process.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
