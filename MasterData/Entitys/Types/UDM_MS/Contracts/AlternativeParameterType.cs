namespace Opcenter.Sdk.MasterData.Entitys.Types.UDM_MS.Contracts;

/// <summary>
/// FOR INTERNAL USE ONLY.
/// </summary>
public class AlternativeParameterType
{
    /// <summary>
    /// The specific element inside a Bill of Materials, for which one or more alternative can be defined.
    /// </summary>
    public int AlternativeElement { get; set; }

    /// <summary>
    /// Collection of BoM Items to be used as alternatives for a specific BoM element.
    /// </summary>
    public int AlternativeGroup { get; set; }

    /// <summary>
    /// If set to True, indicates the group of BoM Items currently used among the alternative groups, for a
    /// specific BoM element.
    /// </summary>
    public bool IsDefault { get; set; }
}
