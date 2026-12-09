using Opcenter.Sdk.MasterData.Entitys.Types.SistarTask_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SistarTask;

/// <summary>
/// Given a Sistar Task Definition in input, this command browses all the Parameters belonging to the Recipe
/// Category associated with the Task Definition and creates a set of corresponding Task Definition
/// Parameters, with the following convention:
/// </summary>
[OpcenterApp(OpcenterApps.SistarTask)]
public sealed class ImportCategoryParameters
    : AppCommandBase<ImportCategoryParameters, ImportCategoryParameters.Request, ImportCategoryParameters.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ImportCategoryParameters(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ImportCategoryParameters.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskDefinitionId">
        /// The primary key identifier of the Task Definition.
        /// </param>
        public Request(Guid taskDefinitionId)
        {
            TaskDefinitionId = taskDefinitionId;
        }

        /// <summary>
        /// The primary key identifier of the Task Definition.
        /// </summary>
        public Guid TaskDefinitionId { get; }
    }

    /// <summary>
    /// The result returned by ImportCategoryParameters.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The list of the newly created Parameters.
        /// </summary>
        public List<SistarOrderCategoryParameter>? Parameters { get; init; }
    }
}
