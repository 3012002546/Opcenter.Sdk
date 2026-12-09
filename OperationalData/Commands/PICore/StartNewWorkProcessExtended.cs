using Opcenter.Sdk.OperationalData.Entitys.Types.BPF_OP.Contracts;
using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.PICore;

/// <summary>
/// Creates and runs a new Work Process. Checks that the Process Definition exists for the given revision,
/// that the revision is set as current, and that the process definition is set as executable. If the
/// parameter NId is not specified, a value is generated automatically by using the Numbering Pattern for Work
/// Process. If the parameter Name is not specified, the Process Definition name is used as value. If the
/// parameter Description is not specified, the Process Definition description is used as value. The command
/// may return the following error codes:
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class StartNewWorkProcessExtended
    : AppCommandBase<StartNewWorkProcessExtended, StartNewWorkProcessExtended.Request, StartNewWorkProcessExtended.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public StartNewWorkProcessExtended(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for StartNewWorkProcessExtended.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="processDefinitionNId">
        /// The natural key identifier of the Process Definition. Maximum length: 255
        /// </param>
        public Request(string processDefinitionNId)
        {
            ArgumentNullException.ThrowIfNull(processDefinitionNId);

            ProcessDefinitionNId = processDefinitionNId;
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
        public string? NId { get; init; }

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
    /// The result returned by StartNewWorkProcessExtended.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the new Work Process.
        /// </summary>
        public Guid? WorkProcessId { get; init; }

        /// <summary>
        /// The natural key identifier of the created work process. Maximum length: 255
        /// </summary>
        public string? WorkProcessNId { get; init; }
    }
}
