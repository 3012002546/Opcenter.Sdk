namespace Opcenter.Sdk.MasterData.Entitys.Types.PRM_MS.Contracts;

/// <summary>
/// Contains Id and Name of the User
/// </summary>
public class UserInfoParameterType
{
    /// <summary>
    /// Primary Key Identifier of the User to be imported. Maximum length: 255
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Name of the User to be imported. Maximum length: 255
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
