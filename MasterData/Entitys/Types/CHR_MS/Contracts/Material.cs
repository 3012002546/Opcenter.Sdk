using Opcenter.Sdk.MasterData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.MasterData.Entitys.Types.CHR_MS.Contracts;

/// <summary>
/// Set of parameters representing a manufacturing Material.
/// </summary>
public class Material
{
    /// <summary>
    /// Natural identifier of the Material. Maximum length: 255
    /// </summary>
    public string NId { get; set; } = string.Empty;

    /// <summary>
    /// Revision of the Material. Maximum length: 255
    /// </summary>
    public string Revision { get; set; } = string.Empty;

    /// <summary>
    /// The lower tolerance value of Variable Characteristic based on the Material.
    /// </summary>
    public QuantityParameterType? LowerTolerance { get; set; }

    /// <summary>
    /// The upper tolerance value of Variable Characteristic based on the Material.
    /// </summary>
    public QuantityParameterType? UpperTolerance { get; set; }

    /// <summary>
    /// The nominal tolerance value of Variable Characteristic based on the Material.
    /// </summary>
    public QuantityParameterType? NominalValue { get; set; }
}
