using Opcenter.Sdk.Librarys.EQU_MS.Entities;
using Opcenter.Sdk.Librarys.Scale_MS.Contracts;

namespace Opcenter.Sdk.Librarys.Scale_MS.Facets;

/// <summary>
/// The ScaleConfigurationProperties facet published by Scale_MS for EquipmentConfiguration.
/// </summary>
public interface IScaleConfigurationProperties : IEquipmentConfigurationFacet
{
    /// <summary>
    /// The name of the Opcenter Connect Adapter to be used to communicate with the physical scale. Maximum
    /// length: 255
    /// </summary>
    string? ConnectAdapterName { get; }

    /// <summary>
    /// The Opcenter Channel Source associated to the Opcenter Connect Adapter used to communicate with the
    /// physical scale. Maximum length: 255
    /// </summary>
    string? ConnectChannelSource { get; }

    /// <summary>
    /// The port of the Opcenter Connect Channel Source to be used to communicate with the physical scale.
    /// Maximum length: 255
    /// </summary>
    string? ConnectChannelSourcePort { get; }

    /// <summary>
    /// The ScaleType value.
    /// </summary>
    ScaleTypes? ScaleType { get; }
}

/// <summary>
/// The Scale_MS extension of EquipmentConfiguration.
/// </summary>
public sealed class ScaleConfigurationProperties : EquipmentConfigurationFacet, IScaleConfigurationProperties
{
    /// <inheritdoc />
    public string? ConnectAdapterName { get; set; }

    /// <inheritdoc />
    public string? ConnectChannelSource { get; set; }

    /// <inheritdoc />
    public string? ConnectChannelSourcePort { get; set; }

    /// <inheritdoc />
    public ScaleTypes? ScaleType { get; set; }
}
