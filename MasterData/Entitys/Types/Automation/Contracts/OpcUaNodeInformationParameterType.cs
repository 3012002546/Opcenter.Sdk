namespace Opcenter.Sdk.MasterData.Entitys.Types.Automation.Contracts;

/// <summary>
/// Describes the properties of an OPC UA node.
/// </summary>
public class OpcUaNodeInformationParameterType
{
    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string AddressBrowsePath { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string AddressNodeId { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// - Maximum length: 255
    /// </summary>
    public string NodeId { get; set; } = string.Empty;

    /// <summary>
    /// -
    /// </summary>
    public OpcUaNodeType NodeType { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public OpcUaNodeDataType DataType { get; set; }

    /// <summary>
    /// -
    /// </summary>
    public bool? IsArray { get; set; }
}
