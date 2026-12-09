namespace Opcenter.Sdk.MasterData.Commands.MaterialLabeling;

/// <summary>
/// This command is used to update the properties on the MaterialLabeling facet, when updating a Material.
/// </summary>
[OpcenterApp(OpcenterApps.MaterialLabeling)]
public sealed class MaterialLabeling_UpdateMaterialLabeling
    : AppCommandBase<MaterialLabeling_UpdateMaterialLabeling, MaterialLabeling_UpdateMaterialLabeling.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public MaterialLabeling_UpdateMaterialLabeling(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for MaterialLabeling_UpdateMaterialLabeling.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Labeling that is going to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Labeling that is going to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// (Optional) The natural key identifier of the Label Template used for Material Label Printing.
        /// Maximum length: 255
        /// </summary>
        public string? DefaultLabelTemplateNId { get; init; }

        /// <summary>
        /// (Optional) The natural key identifier of the Label Template used for Sample Label Printing.
        /// Maximum length: 255
        /// </summary>
        public string? SampleLabelTemplateNId { get; init; }
    }
}
