namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Configures the Material Template to be read-only by setting the attribute IsFrozen to True.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class FreezeMaterialTemplate
    : AppCommandBase<FreezeMaterialTemplate, FreezeMaterialTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeMaterialTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeMaterialTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Material Template.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Material Template.
        /// </summary>
        public Guid Id { get; }
    }
}
