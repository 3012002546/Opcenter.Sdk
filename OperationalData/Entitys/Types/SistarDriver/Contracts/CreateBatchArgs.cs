namespace Opcenter.Sdk.OperationalData.Entitys.Types.SistarDriver.Contracts;

/// <summary>
/// Represents the CreateBatchArgs value used by Opcenter.
/// </summary>
public class CreateBatchArgs
{
    /// <summary>
    /// The Opcenter MESBatchId input field.
    /// </summary>
    public string? MESBatchId { get; set; }

    /// <summary>
    /// The Opcenter SiteNo input field.
    /// </summary>
    public int? SiteNo { get; set; }

    /// <summary>
    /// The Opcenter SiteName input field.
    /// </summary>
    public string? SiteName { get; set; }

    /// <summary>
    /// The Opcenter AreaNo input field.
    /// </summary>
    public int? AreaNo { get; set; }

    /// <summary>
    /// The Opcenter AreaName input field.
    /// </summary>
    public string? AreaName { get; set; }

    /// <summary>
    /// The Opcenter RecCatNo input field.
    /// </summary>
    public int? RecCatNo { get; set; }

    /// <summary>
    /// The Opcenter RecCatName input field.
    /// </summary>
    public string? RecCatName { get; set; }

    /// <summary>
    /// The Opcenter RecipeNo input field.
    /// </summary>
    public int? RecipeNo { get; set; }

    /// <summary>
    /// The Opcenter RecipeName input field.
    /// </summary>
    public string? RecipeName { get; set; }

    /// <summary>
    /// The Opcenter Year input field.
    /// </summary>
    public int? Year { get; set; }

    /// <summary>
    /// The Opcenter LineNo input field.
    /// </summary>
    public int? LineNo { get; set; }

    /// <summary>
    /// The Opcenter LineName input field.
    /// </summary>
    public string? LineName { get; set; }

    /// <summary>
    /// The Opcenter ProductId input field.
    /// </summary>
    public long? ProductId { get; set; }

    /// <summary>
    /// The Opcenter ProductName input field.
    /// </summary>
    public string? ProductName { get; set; }

    /// <summary>
    /// The Opcenter Size input field.
    /// </summary>
    public decimal? Size { get; set; }

    /// <summary>
    /// The Opcenter BatchStartMode input field.
    /// </summary>
    public BatchStartMode BatchStartMode { get; set; }

    /// <summary>
    /// The Opcenter PlannedStartTime input field.
    /// </summary>
    public DateTimeOffset? PlannedStartTime { get; set; }

    /// <summary>
    /// The Opcenter BatchStatus input field.
    /// </summary>
    public BatchStatus BatchStatus { get; set; }

    /// <summary>
    /// The Opcenter OrderNo input field.
    /// </summary>
    public int? OrderNo { get; set; }

    /// <summary>
    /// The Opcenter BatchNo input field.
    /// </summary>
    public int? BatchNo { get; set; }

    /// <summary>
    /// The Opcenter Parameters input field.
    /// </summary>
    public List<SistarSetParameter>? Parameters { get; set; }
}
