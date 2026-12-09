namespace Opcenter.Sdk.MasterData.Entitys.Types.ES_MS.Reading;

/// <summary>
/// Represents the SignerValueType_Siemens_SimaticIT_MasterData_ES_MS_MSModel_Types value used by Opcenter.
/// </summary>
public class SignerValueType_Siemens_SimaticIT_MasterData_ES_MS_MSModel_Types
{
    /// <summary>
    /// The Opcenter Type input field.
    /// </summary>
    public SignatureTypeEnum? Type { get; set; }

    /// <summary>
    /// The Opcenter Id input field.
    /// </summary>
    public string? Id { get; set; }

    /// <summary>
    /// The Opcenter Name input field.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The Opcenter FullName input field.
    /// </summary>
    public string? FullName { get; set; }
}
