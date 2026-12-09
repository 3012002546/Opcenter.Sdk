namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the BatchDetailProperties value used by Opcenter.
/// </summary>
public class BatchDetailProperties
{
    /// <summary>
    /// The Opcenter ActualEndTime input field.
    /// </summary>
    public DateTimeOffset? ActualEndTime { get; set; }

    /// <summary>
    /// The Opcenter ActualStartTime input field.
    /// </summary>
    public DateTimeOffset? ActualStartTime { get; set; }

    /// <summary>
    /// The Opcenter BatchHandle input field. Maximum length: 255.
    /// </summary>
    public string BatchHandle { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter BatchName input field. Maximum length: 255.
    /// </summary>
    public string BatchName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter BatchStartMode input field. Maximum length: 255.
    /// </summary>
    public string BatchStartMode { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter CreatedFromMes input field.
    /// </summary>
    public bool CreatedFromMes { get; set; }

    /// <summary>
    /// The Opcenter CreationTime input field.
    /// </summary>
    public DateTimeOffset? CreationTime { get; set; }

    /// <summary>
    /// The Opcenter CurrentState input field. Maximum length: 255.
    /// </summary>
    public string CurrentState { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter CurrentStateExtended input field.
    /// </summary>
    public string? CurrentStateExtended { get; set; }

    /// <summary>
    /// The Opcenter FormulaCategory input field. Maximum length: 255.
    /// </summary>
    public string? FormulaCategory { get; set; }

    /// <summary>
    /// The Opcenter FormulaName input field. Maximum length: 255.
    /// </summary>
    public string? FormulaName { get; set; }

    /// <summary>
    /// The Opcenter FormulaVersion input field. Maximum length: 255.
    /// </summary>
    public string? FormulaVersion { get; set; }

    /// <summary>
    /// The Opcenter LastModificationTime input field.
    /// </summary>
    public DateTimeOffset? LastModificationTime { get; set; }

    /// <summary>
    /// The Opcenter OldState input field. Maximum length: 255.
    /// </summary>
    public string? OldState { get; set; }

    /// <summary>
    /// The Opcenter OrderName input field. Maximum length: 255.
    /// </summary>
    public string OrderName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter PlannedEndTime input field.
    /// </summary>
    public DateTimeOffset? PlannedEndTime { get; set; }

    /// <summary>
    /// The Opcenter PlannedStartTime input field.
    /// </summary>
    public DateTimeOffset? PlannedStartTime { get; set; }

    /// <summary>
    /// The Opcenter ProductCode input field. Maximum length: 255.
    /// </summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter ProductName input field. Maximum length: 255.
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// The Opcenter Quantity input field.
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// The Opcenter RecipeProcedureName input field. Maximum length: 255.
    /// </summary>
    public string? RecipeProcedureName { get; set; }

    /// <summary>
    /// The Opcenter RecipeProcedureVersion input field. Maximum length: 255.
    /// </summary>
    public string? RecipeProcedureVersion { get; set; }

    /// <summary>
    /// The Opcenter UomName input field. Maximum length: 255.
    /// </summary>
    public string? UomName { get; set; }

    /// <summary>
    /// The Opcenter UomId input field. Maximum length: 255.
    /// </summary>
    public string? UomId { get; set; }

    /// <summary>
    /// The Opcenter OldStateExtended input field.
    /// </summary>
    public string? OldStateExtended { get; set; }

    /// <summary>
    /// The Opcenter OrderCategoryName input field. Maximum length: 255.
    /// </summary>
    public string? OrderCategoryName { get; set; }

    /// <summary>
    /// The Opcenter Parameters input field.
    /// </summary>
    public List<ParameterGet>? Parameters { get; set; }
}
