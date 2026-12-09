namespace Opcenter.Sdk.MasterData.Commands.PIMaterial;

/// <summary>
/// Deletes the given Material Property Attribute Entity.
/// </summary>
[OpcenterApp(OpcenterApps.PIMaterial)]
public sealed class PIMaterial_DeleteMaterialPropertyAttribute
    : AppCommandBase<PIMaterial_DeleteMaterialPropertyAttribute, PIMaterial_DeleteMaterialPropertyAttribute.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public PIMaterial_DeleteMaterialPropertyAttribute(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for PIMaterial_DeleteMaterialPropertyAttribute.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Property Attribute.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Property Attribute.
        /// </summary>
        public Guid Id { get; }
    }
}
