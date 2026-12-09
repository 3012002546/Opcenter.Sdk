using Opcenter.Sdk.OperationalData.Entitys.Types.BPF_OP.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Creates and runs a new Work Process.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class StartNewWorkProcess
    : AppCommandBase<StartNewWorkProcess, StartNewWorkProcess.Request, StartNewWorkProcess.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public StartNewWorkProcess(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for StartNewWorkProcess.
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
        /// List of the values for the Work Process Paramenter.
        /// </summary>
        public List<ParameterValueParameterType>? ParameterValues { get; init; }

        /// <summary>
        /// List of the values of the Work Process Context User Fields.
        /// </summary>
        public List<ContextUserFieldValueParameterType>? ContextUserFieldValues { get; init; }

        /// <summary>
        /// A unified identifier for a chain of commands/events.
        /// </summary>
        public Guid? ChainId { get; init; }

        /// <summary>
        /// The natural key identifier of the new Work Process. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// A unified identifier of the parent Work Process.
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
    /// The result returned by StartNewWorkProcess.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Work Process.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
