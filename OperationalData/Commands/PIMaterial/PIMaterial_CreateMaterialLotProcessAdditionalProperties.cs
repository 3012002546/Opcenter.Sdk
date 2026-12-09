namespace Opcenter.Sdk.OperationalData.Commands.PIMaterial;

/// <summary>
/// Adds a Facet to the given MaterialLot Entity, adding process-related properties. This command checks if
/// the MaterialLot exists, if not the error 12108 is returned. In case the command cannot calculate the value
/// of the ExpiryDate attribute, error 12109 is returned. In case the command cannot calculate the value of
/// the DLU attribute, error 12110 is returned.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_CreateMaterialLotProcessAdditionalProperties
    : AppCommandBase<PIMaterial_CreateMaterialLotProcessAdditionalProperties, PIMaterial_CreateMaterialLotProcessAdditionalProperties.Request, PIMaterial_CreateMaterialLotProcessAdditionalProperties.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_CreateMaterialLotProcessAdditionalProperties(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_CreateMaterialLotProcessAdditionalProperties.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialLotNId">
        /// The natural key identifier of the Material Lot. Maximum length: 255
        /// </param>
        public Request(string materialLotNId)
        {
            ArgumentNullException.ThrowIfNull(materialLotNId);

            MaterialLotNId = materialLotNId;
        }

        /// <summary>
        /// The natural key identifier of the Material Lot. Maximum length: 255
        /// </summary>
        public string MaterialLotNId { get; }
    }

    /// <summary>
    /// The result returned by PIMaterial_CreateMaterialLotProcessAdditionalProperties.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Facet, created by this command, representing the additional
        /// Properties of the given Material Lot.
        /// </summary>
        public Guid? ProcessAdditionalPropertiesId { get; init; }
    }
}
