namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Creates a Storage Hierarchy.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class CreateStorageHierarchy
    : AppCommandBase<CreateStorageHierarchy, CreateStorageHierarchy.Request, CreateStorageHierarchy.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateStorageHierarchy(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateStorageHierarchy.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the Storage Hierarchy. Maximum length: 255
        /// </param>
        /// <param name="equipmentGraphConfigurationNId">
        /// The natural identifier of the Equipment Graph the Storage Hierarchy points to. Maximum length: 255
        /// </param>
        public Request(string nId, string equipmentGraphConfigurationNId)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(equipmentGraphConfigurationNId);

            NId = nId;
            EquipmentGraphConfigurationNId = equipmentGraphConfigurationNId;
        }

        /// <summary>
        /// The natural identifier of the Storage Hierarchy. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Storage Hierarchy. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Storage Hierarchy. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The natural identifier of the Equipment Graph the Storage Hierarchy points to. Maximum length: 255
        /// </summary>
        public string EquipmentGraphConfigurationNId { get; }
    }

    /// <summary>
    /// The result returned by CreateStorageHierarchy.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary identifier of the newly created Storage Hierarchy.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
