namespace Opcenter.Sdk.MasterData.Commands.PIMaterial;

/// <summary>
/// Updates the Facet UpdateMaterialPropertyExt fields, extension of Material Property Entity.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_UpdateMaterialPropertyExt
    : AppCommandBase<PIMaterial_UpdateMaterialPropertyExt, PIMaterial_UpdateMaterialPropertyExt.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_UpdateMaterialPropertyExt(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_UpdateMaterialPropertyExt.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The unique identifier of the Material Property.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The unique identifier of the Material Property.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The category of the Material Property. Maximum length: 512
        /// </summary>
        public string? PropertyCategory { get; init; }

        /// <summary>
        /// The kind of ERP object related to the Material Property. For internal use only. A kind of ERP
        /// Object is "Characteristic". Maximum length: 255
        /// </summary>
        public string? ERPObject { get; init; }
    }
}
