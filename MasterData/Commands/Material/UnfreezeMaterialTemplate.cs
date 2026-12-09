namespace Opcenter.Sdk.MasterData.Commands.Material;

/// <summary>
/// Removes the read-only setting from the Material Template by setting the attribute IsFrozen to False.
/// </summary>
[OpcenterApp(OpcenterApps.Material)]
public sealed class UnfreezeMaterialTemplate
    : AppCommandBase<UnfreezeMaterialTemplate, UnfreezeMaterialTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeMaterialTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeMaterialTemplate.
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
