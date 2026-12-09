using Opcenter.Sdk.ReferenceData.Entitys.UDM_RF.Types;

namespace Opcenter.Sdk.MasterData.Commands.PIMaterial;

/// <summary>
/// Updates Material Property Attribute to a given Material Property.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_UpdateMaterialPropertyAttribute
    : AppCommandBase<PIMaterial_UpdateMaterialPropertyAttribute, PIMaterial_UpdateMaterialPropertyAttribute.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_UpdateMaterialPropertyAttribute(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_UpdateMaterialPropertyAttribute.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Property Attribute.
        /// </param>
        /// <param name="attributeType">
        /// The type of the Material Property Attribute.
        /// </param>
        public Request(Guid id, SupportedTypes attributeType)
        {
            Id = id;
            AttributeType = attributeType;
        }

        /// <summary>
        /// The primary key identifier of the Material Property Attribute.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The type of the Material Property Attribute.
        /// </summary>
        public SupportedTypes AttributeType { get; }

        /// <summary>
        /// The value of the Material Property Attribute. Maximum length: 255
        /// </summary>
        public string? AttributeValue { get; init; }
    }
}
