namespace Opcenter.Sdk.OperationalData.Entitys.Types.SBDriver.Contracts;

/// <summary>
/// Represents the ParameterGet value used by Opcenter.
/// </summary>
public class ParameterGet
{
    /// <summary>
    /// The Opcenter ParameterId input field. Maximum length: 255.
    /// </summary>
    public string? ParameterId { get; set; }

    /// <summary>
    /// The Opcenter ParameterName input field. Maximum length: 255.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// The Opcenter Scalable input field.
    /// </summary>
    public bool? Scalable { get; set; }

    /// <summary>
    /// The Opcenter ScalingId input field. Maximum length: 255.
    /// </summary>
    public string? ScalingId { get; set; }

    /// <summary>
    /// The Opcenter ContID input field. Maximum length: 255.
    /// </summary>
    public string? ContID { get; set; }

    /// <summary>
    /// The Opcenter TermID input field. Maximum length: 255.
    /// </summary>
    public string? TermID { get; set; }

    /// <summary>
    /// The Opcenter ParameterUsage input field. Maximum length: 255.
    /// </summary>
    public string? ParameterUsage { get; set; }

    /// <summary>
    /// The Opcenter DataTypeId input field. Maximum length: 255.
    /// </summary>
    public string? DataTypeId { get; set; }

    /// <summary>
    /// The Opcenter DataTypeName input field. Maximum length: 255.
    /// </summary>
    public string? DataTypeName { get; set; }

    /// <summary>
    /// The Opcenter UomId input field. Maximum length: 255.
    /// </summary>
    public string? UomId { get; set; }

    /// <summary>
    /// The Opcenter UomName input field. Maximum length: 255.
    /// </summary>
    public string? UomName { get; set; }

    /// <summary>
    /// The Opcenter SetPoint input field. Maximum length: 512.
    /// </summary>
    public string? SetPoint { get; set; }

    /// <summary>
    /// The Opcenter SetPointId input field. Maximum length: 255.
    /// </summary>
    public string? SetPointId { get; set; }

    /// <summary>
    /// The Opcenter ActualValue input field. Maximum length: 512.
    /// </summary>
    public string? ActualValue { get; set; }

    /// <summary>
    /// The Opcenter ActualValueId input field. Maximum length: 255.
    /// </summary>
    public string? ActualValueId { get; set; }

    /// <summary>
    /// The Opcenter LowValue input field.
    /// </summary>
    public string? LowValue { get; set; }

    /// <summary>
    /// The Opcenter LowValueId input field. Maximum length: 255.
    /// </summary>
    public string? LowValueId { get; set; }

    /// <summary>
    /// The Opcenter HiValue input field.
    /// </summary>
    public string? HiValue { get; set; }

    /// <summary>
    /// The Opcenter HiValueId input field. Maximum length: 255.
    /// </summary>
    public string? HiValueId { get; set; }

    /// <summary>
    /// The Opcenter MaterialId input field. Maximum length: 255.
    /// </summary>
    public string? MaterialId { get; set; }

    /// <summary>
    /// The Opcenter MaterialCode input field. Maximum length: 255.
    /// </summary>
    public string? MaterialCode { get; set; }

    /// <summary>
    /// The Opcenter MaterialName input field. Maximum length: 255.
    /// </summary>
    public string? MaterialName { get; set; }
}
