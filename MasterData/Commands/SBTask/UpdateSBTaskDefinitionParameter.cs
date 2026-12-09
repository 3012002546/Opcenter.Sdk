using Opcenter.Sdk.MasterData.Entitys.Types.CT_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.SBTask;

/// <summary>
/// Updates a specific SBTaskDefinition parameter.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public sealed class UpdateSBTaskDefinitionParameter
    : AppCommandBase<UpdateSBTaskDefinitionParameter, UpdateSBTaskDefinitionParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateSBTaskDefinitionParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateSBTaskDefinitionParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="taskDefinitionId">
        /// The identifier of the SBTaskDefinition.
        /// </param>
        /// <param name="sBTaskDefinitionParameter">
        /// The parameter that has to be updated.
        /// </param>
        public Request(
            Guid taskDefinitionId,
            Opcenter.Sdk.MasterData.Entitys.Types.CT_MS.Contracts.SBTaskDefinitionParameterType sBTaskDefinitionParameter)
        {
            ArgumentNullException.ThrowIfNull(sBTaskDefinitionParameter);

            TaskDefinitionId = taskDefinitionId;
            SBTaskDefinitionParameter = sBTaskDefinitionParameter;
        }

        /// <summary>
        /// The identifier of the SBTaskDefinition.
        /// </summary>
        public Guid TaskDefinitionId { get; }

        /// <summary>
        /// The parameter that has to be updated.
        /// </summary>
        public SBTaskDefinitionParameterType SBTaskDefinitionParameter { get; }
    }
}
