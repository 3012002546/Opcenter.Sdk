namespace Opcenter.Sdk.OperationalData.Commands.Material;

/// <summary>
/// Configures the Material Lot Template to be read-only by setting the attribute IsFrozen to True.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class FreezeMaterialLotTemplate
    : AppCommandBase<FreezeMaterialLotTemplate, FreezeMaterialLotTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeMaterialLotTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeMaterialLotTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Lot Template.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Lot Template.
        /// </summary>
        public Guid Id { get; }
    }
}
