namespace Opcenter.Sdk.MasterData.Commands.EquipmentAllocation;

/// <summary>
/// Creates a new Equipment Release Task Definition. Equipment Release Task Definitions are designed for
/// instantiating Tasks that can be used to release allocated equipment. The Task Definition is created with
/// the following Task Parameters:
/// </summary>
[OpcenterApp(OpcenterApps.EquipmentAllocation)]
public sealed class EquipmentAllocation_CreateEquipmentReleaseTaskDefinition
    : AppCommandBase<EquipmentAllocation_CreateEquipmentReleaseTaskDefinition, EquipmentAllocation_CreateEquipmentReleaseTaskDefinition.Request, EquipmentAllocation_CreateEquipmentReleaseTaskDefinition.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public EquipmentAllocation_CreateEquipmentReleaseTaskDefinition(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for EquipmentAllocation_CreateEquipmentReleaseTaskDefinition.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the Equipment Allocation Task Definition. Maximum length: 255
        /// </param>
        /// <param name="revision">
        /// The revision of the Equipment Release Task Definition. Maximum length: 128.
        /// </param>
        public Request(string nId, string revision)
        {
            ArgumentNullException.ThrowIfNull(nId);
            ArgumentNullException.ThrowIfNull(revision);

            NId = nId;
            Revision = revision;
        }

        /// <summary>
        /// The natural identifier of the Equipment Allocation Task Definition. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Task Definition. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Equipment Release Task Definition. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The revision of the Equipment Release Task Definition. Maximum length: 128.
        /// </summary>
        public string Revision { get; }
    }

    /// <summary>
    /// The result returned by EquipmentAllocation_CreateEquipmentReleaseTaskDefinition.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the created Task Definition.
        /// </summary>
        public Guid? TaskDefinitionId { get; init; }
    }
}
