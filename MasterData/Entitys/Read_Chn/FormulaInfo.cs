using Opcenter.Sdk.MasterData.Entitys.Types.Read_Chn.Contracts;

namespace Opcenter.Sdk.MasterData.Entitys.Read_Chn;

/// <summary>
/// Represents a set of data specifying the Batch Formula. Each time a Formula is created/updated/deleted, the
/// entity is updated, through SIT BIL. This means that the FormulaInfo entity represents a copy, contantly
/// updated, of the Formula stored in the engineering database of SIMATIC BATCH.
/// </summary>
public class FormulaInfo : Entity
{
    /// <summary>
    /// The Formula content. Maximum length: 2147483647
    /// </summary>
    public byte[]? Data { get; set; }

    /// <summary>
    /// The set of properties contained in a Formula record. Part of the logical key in the Opcenter model.
    /// </summary>
    public BatchHeaderInfo? Header { get; set; }

    /// <summary>
    /// Identifier of the entity referenced by MasterRecipeInfo.
    /// </summary>
    public Guid? MasterRecipeInfo_Id { get; set; }
}
