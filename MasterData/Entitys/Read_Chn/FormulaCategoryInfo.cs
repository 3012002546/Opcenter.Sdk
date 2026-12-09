namespace Opcenter.Sdk.MasterData.Entitys.Read_Chn;

/// <summary>
/// Represents a set of data specifying the Batch Formula. Each time a Formula is created/updated/deleted, the
/// entity is updated, through SIT BIL. This means that the FormulaInfo entity represents a copy, contantly
/// updated, of the Formula stored in the engineering database of SIMATIC BATCH.
/// </summary>
[OpcenterApp(OpcenterApps.SBTask)]
public class FormulaCategoryInfo : Entity<FormulaCategoryInfo>
{
    /// <summary>
    /// The name of the PCell. Maximum length: 255 Part of the logical key in the Opcenter model.
    /// </summary>
    public string PCellName { get; set; } = string.Empty;

    /// <summary>
    /// The Formula Category list content. Data can be retrieved by calling the commands provided by Read_Chn
    /// Functional Block. Maximum length: 1073741824
    /// </summary>
    public byte[]? Data { get; set; }
}
