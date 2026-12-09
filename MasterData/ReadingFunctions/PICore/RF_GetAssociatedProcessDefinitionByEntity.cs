using Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts;

namespace Opcenter.Sdk.MasterData.ReadingFunctions.PICore;

/// <summary>
/// Lists the process definitions associated to an entity, named main entity, and the process definitions
/// associated to the entities related to the main entity.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class RF_GetAssociatedProcessDefinitionByEntity
    : ReadingFunctionBase<RF_GetAssociatedProcessDefinitionByEntity, RF_GetAssociatedProcessDefinitionByEntity.Request, RF_GetAssociatedProcessDefinitionByEntity.Response>
{
    private RF_GetAssociatedProcessDefinitionByEntity()
    {
    }

    /// <summary>
    /// Input parameters for RF_GetAssociatedProcessDefinitionByEntity.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="mainEntity">
        /// An entity, called main to distinguish from potential related entities.
        /// </param>
        public Request(
            Opcenter.Sdk.MasterData.Entitys.Types.PICore.Contracts.EntityAssociatedToProcessDefinitionParameterType mainEntity)
        {
            ArgumentNullException.ThrowIfNull(mainEntity);

            MainEntity = mainEntity;
        }

        /// <summary>
        /// An entity, called main to distinguish from potential related entities.
        /// </summary>
        public EntityAssociatedToProcessDefinitionParameterType MainEntity { get; }

        /// <summary>
        /// List of entities related to the main entity.
        /// </summary>
        public List<EntityAssociatedToProcessDefinitionParameterType>? RelatedEntities { get; init; }
    }

    /// <summary>
    /// One record returned by RF_GetAssociatedProcessDefinitionByEntity.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// List of process definitions associated to the main entity or others.
        /// </summary>
        public List<ProcessDefinitionParameterType>? ProcessDefinitions { get; init; }
    }
}
