namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Configures the Bill of Materials Template to be read-only by setting the attribute IsFrozen to True.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class FreezeBillOfMaterialsTemplate
    : AppCommandBase<FreezeBillOfMaterialsTemplate, FreezeBillOfMaterialsTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeBillOfMaterialsTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeBillOfMaterialsTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials Template.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials Template.
        /// </summary>
        public Guid Id { get; }
    }
}
