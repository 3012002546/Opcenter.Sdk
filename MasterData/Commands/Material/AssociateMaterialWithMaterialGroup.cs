namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Associates a Material Group to a Material.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class AssociateMaterialWithMaterialGroup
    : AppCommandBase<AssociateMaterialWithMaterialGroup, AssociateMaterialWithMaterialGroup.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateMaterialWithMaterialGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateMaterialWithMaterialGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialGroupId">
        /// The Opcenter MaterialGroupId input field.
        /// </param>
        /// <param name="materialNId">
        /// The Opcenter MaterialNId input field. Maximum length: 255.
        /// </param>
        public Request(Guid materialGroupId, string materialNId)
        {
            ArgumentNullException.ThrowIfNull(materialNId);

            MaterialGroupId = materialGroupId;
            MaterialNId = materialNId;
        }

        /// <summary>
        /// The Opcenter MaterialGroupId input field.
        /// </summary>
        public Guid MaterialGroupId { get; }

        /// <summary>
        /// The Opcenter MaterialNId input field. Maximum length: 255.
        /// </summary>
        public string MaterialNId { get; }

        /// <summary>
        /// The Opcenter MaterialRevision input field. Maximum length: 128.
        /// </summary>
        public string? MaterialRevision { get; init; }

        /// <summary>
        /// The Opcenter MaterialUId input field. Maximum length: 384.
        /// </summary>
        public string? MaterialUId { get; init; }
    }
}
