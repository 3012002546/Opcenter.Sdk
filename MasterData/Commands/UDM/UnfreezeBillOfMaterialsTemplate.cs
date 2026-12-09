namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Removes the read-only setting from the Bill of Materials Template by setting the attribute IsFrozen to
/// False.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UnfreezeBillOfMaterialsTemplate
    : AppCommandBase<UnfreezeBillOfMaterialsTemplate, UnfreezeBillOfMaterialsTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeBillOfMaterialsTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeBillOfMaterialsTemplate.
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
