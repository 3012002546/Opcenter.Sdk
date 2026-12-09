using Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Document;

/// <summary>
/// Retrieves all the DocumentEntityLink records associated with the SourceLinkedEntityId and the
/// SourceLinkedEntityType. Also, it creates copies of these links by associating them with the
/// TargetLinkedEntityId and the TargetLinkedEntityType.
/// </summary>
[OpcenterApp(OpcenterApps.Document)]
public sealed class CopyDocumentEntityLinksFromSourceEntityListToTargetEntityList
    : AppCommandBase<CopyDocumentEntityLinksFromSourceEntityListToTargetEntityList, CopyDocumentEntityLinksFromSourceEntityListToTargetEntityList.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CopyDocumentEntityLinksFromSourceEntityListToTargetEntityList(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CopyDocumentEntityLinksFromSourceEntityListToTargetEntityList.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="entityLinkToCopyParameterTypes">
        /// List of the source Document Entities to be copied into the target Document Entities.
        /// </param>
        public Request(
            List<Opcenter.Sdk.MasterData.Entitys.Types.DOC_MS.Contracts.EntityLinkToCopyParameterType> entityLinkToCopyParameterTypes)
        {
            ArgumentNullException.ThrowIfNull(entityLinkToCopyParameterTypes);

            EntityLinkToCopyParameterTypes = entityLinkToCopyParameterTypes;
        }

        /// <summary>
        /// List of the source Document Entities to be copied into the target Document Entities.
        /// </summary>
        public List<EntityLinkToCopyParameterType> EntityLinkToCopyParameterTypes { get; }
    }
}
