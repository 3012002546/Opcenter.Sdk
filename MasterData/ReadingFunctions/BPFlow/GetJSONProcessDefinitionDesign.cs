using Opcenter.Sdk.MasterData.Entitys.Types.BPFlow.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.BPFlow;

/// <summary>
/// Retrieves the Design of an existing Process Definition transorming it from the BPMN format to a JSON
/// format.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class GetJSONProcessDefinitionDesign
    : ReadingFunctionBase<GetJSONProcessDefinitionDesign, GetJSONProcessDefinitionDesign.Request, GetJSONProcessDefinitionDesign.Response>
{
    private GetJSONProcessDefinitionDesign()
    {
    }

    /// <summary>
    /// Input parameters for GetJSONProcessDefinitionDesign.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Process Definition to be retrieved.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Process Definition to be retrieved.
        /// </summary>
        public Guid Id { get; }
    }

    /// <summary>
    /// One record returned by GetJSONProcessDefinitionDesign.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// The structure of the Business Process Model. Maximum length: 2147483647
        /// </summary>
        public string? Model { get; init; }

        /// <summary>
        /// The list of information about User Task and User Activity for tree structure view.
        /// </summary>
        public List<TreeStructure>? TreeData { get; init; }
    }
}
