using Opcenter.Sdk.MasterData.Entitys.Types.PIMaterial_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.PIMaterial;

/// <summary>
/// Creates Material Property Attributes to a given Material Property.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_CreateMaterialPropertyAttributes
    : AppCommandBase<PIMaterial_CreateMaterialPropertyAttributes, PIMaterial_CreateMaterialPropertyAttributes.Request, PIMaterial_CreateMaterialPropertyAttributes.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_CreateMaterialPropertyAttributes(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_CreateMaterialPropertyAttributes.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="materialPropertyId">
        /// The unique identifier of the Material Property.
        /// </param>
        /// <param name="propertyAttributes">
        /// The list of Attributes to be added to the Material Property.
        /// </param>
        public Request(
            Guid materialPropertyId,
            List<Opcenter.Sdk.MasterData.Entitys.Types.PIMaterial_MS.Contracts.PropertyAttributeParameterType> propertyAttributes)
        {
            ArgumentNullException.ThrowIfNull(propertyAttributes);

            MaterialPropertyId = materialPropertyId;
            PropertyAttributes = propertyAttributes;
        }

        /// <summary>
        /// The unique identifier of the Material Property.
        /// </summary>
        public Guid MaterialPropertyId { get; }

        /// <summary>
        /// The list of Attributes to be added to the Material Property.
        /// </summary>
        public List<PropertyAttributeParameterType> PropertyAttributes { get; }
    }

    /// <summary>
    /// The result returned by PIMaterial_CreateMaterialPropertyAttributes.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// List of the primary key identifiers of the Material Properties Attribues added to the Material
        /// Property.
        /// </summary>
        public List<Guid>? PropertyAttributesIds { get; init; }
    }
}
