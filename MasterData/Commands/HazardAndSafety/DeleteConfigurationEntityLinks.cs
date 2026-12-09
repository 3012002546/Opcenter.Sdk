namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Deletes each ConfigurationEntityLink linked to an Entity.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class DeleteConfigurationEntityLinks
    : AppCommandBase<DeleteConfigurationEntityLinks, DeleteConfigurationEntityLinks.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteConfigurationEntityLinks(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteConfigurationEntityLinks.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="linkedEntityId">
        /// -
        /// </param>
        /// <param name="linkedEntityType">
        /// - Maximum length: 255
        /// </param>
        public Request(Guid linkedEntityId, string linkedEntityType)
        {
            ArgumentNullException.ThrowIfNull(linkedEntityType);

            LinkedEntityId = linkedEntityId;
            LinkedEntityType = linkedEntityType;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid LinkedEntityId { get; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string LinkedEntityType { get; }
    }
}
