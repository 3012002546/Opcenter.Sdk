namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the CreateBatchArgs value used by Opcenter.
/// </summary>
public class CreateBatchArgs
{
    /// <summary>
    /// The Opcenter OrderCategory input field. Maximum length: 255.
    /// </summary>
    public string OrderCategory { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter OrderName input field. Maximum length: 255.
    /// </summary>
    public string OrderName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter BatchName input field. Maximum length: 255.
    /// </summary>
    public string BatchName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter SetToRelease input field.
    /// </summary>
    public bool SetToRelease { get; set; }

    /// <summary>
    /// The Opcenter BatchStartMode input field. Maximum length: 255.
    /// </summary>
    public string BatchStartMode { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Quantity input field.
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// The Opcenter Parameters input field.
    /// </summary>
    public List<ParameterSet>? Parameters { get; set; }

    /// <summary>
    /// The Opcenter PlannedEndTime input field.
    /// </summary>
    public DateTimeOffset? PlannedEndTime { get; set; }

    /// <summary>
    /// The Opcenter PlannedStartTime input field.
    /// </summary>
    public DateTimeOffset? PlannedStartTime { get; set; }

    /// <summary>
    /// The Opcenter FormulaVersion input field. Maximum length: 255.
    /// </summary>
    public string? FormulaVersion { get; set; }

    /// <summary>
    /// The Opcenter FormulaName input field. Maximum length: 255.
    /// </summary>
    public string? FormulaName { get; set; }

    /// <summary>
    /// The Opcenter FormulaCategoryName input field. Maximum length: 255.
    /// </summary>
    public string? FormulaCategoryName { get; set; }

    /// <summary>
    /// The Opcenter MasterRecipeVersion input field. Maximum length: 255.
    /// </summary>
    public string? MasterRecipeVersion { get; set; }

    /// <summary>
    /// The Opcenter MasterRecipeName input field. Maximum length: 255.
    /// </summary>
    public string? MasterRecipeName { get; set; }

    /// <summary>
    /// The Opcenter BatchDescription input field.
    /// </summary>
    public string? BatchDescription { get; set; }

    /// <summary>
    /// The Opcenter OrderLatestEndTime input field.
    /// </summary>
    public DateTimeOffset? OrderLatestEndTime { get; set; }

    /// <summary>
    /// The Opcenter OrderEarliestStartTime input field.
    /// </summary>
    public DateTimeOffset? OrderEarliestStartTime { get; set; }

    /// <summary>
    /// The Opcenter OrderPlannedQuantity input field.
    /// </summary>
    public decimal? OrderPlannedQuantity { get; set; }

    /// <summary>
    /// The Opcenter OrderDescription input field.
    /// </summary>
    public string? OrderDescription { get; set; }

    /// <summary>
    /// The Opcenter OrderCategoryDescription input field.
    /// </summary>
    public string? OrderCategoryDescription { get; set; }

    /// <summary>
    /// The Opcenter OrderCategoryFolderName input field. Maximum length: 255.
    /// </summary>
    public string? OrderCategoryFolderName { get; set; }
}
