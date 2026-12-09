using Opcenter.Sdk.MasterData.Entitys.Types.EQU_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Equipment;

/// <summary>
/// Manages an Equipment Graph Configuration. If the Equipment Graph Configuration, specified by NId, exists,
/// the command updates its name and/or description, the lists of its node and its links; otherwise, it
/// creates a new Equipment Graph Configuration. In this latter case, if the EquipmentGraphLinkConfigurations
/// list contains links, the EquipmentGraphNodeConfigurations list must not be empty.
/// </summary>
[OpcenterApp(OpcenterApps.Equipment)]
public sealed class BulkImportEquipmentGraphConfiguration
    : AppCommandBase<BulkImportEquipmentGraphConfiguration, BulkImportEquipmentGraphConfiguration.Request, BulkImportEquipmentGraphConfiguration.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public BulkImportEquipmentGraphConfiguration(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for BulkImportEquipmentGraphConfiguration.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural key identifier of the Equipment Graph Configuration. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural key identifier of the Equipment Graph Configuration. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name assigned to the Equipment Graph Configuration. Maximum length: 255.
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// Additional information on the Equipment Graph Configuration. Maximum length: 512.
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// The Type of the Equipment Graph. Maximum length: 255
        /// </summary>
        public string? Type { get; init; }

        /// <summary>
        /// List of Equipment Graph Node Configurations, which represent the nodes of the specified Equipment
        /// Graph Configuration.
        /// </summary>
        public List<EquipmentGraphNodeConfigurationParameterType>? EquipmentGraphNodeConfigurations { get; init; }

        /// <summary>
        /// List of Equipment Graph Link Configurations, which represent the links connecting the nodes of the
        /// specified Equipment Graph Configuration.
        /// </summary>
        public List<EquipmentGraphLinkConfigurationParameterType>? EquipmentGraphLinkConfigurations { get; init; }
    }

    /// <summary>
    /// The result returned by BulkImportEquipmentGraphConfiguration.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the Equipment Graph Configuration.
        /// </summary>
        public Guid? Id { get; init; }
    }
}
