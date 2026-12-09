using DEF_MS = Opcenter.Sdk.Librarys.DEF_MS.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Defect App.
/// </summary>
public static class DefectApp
{
    /// <summary>
    /// Queries the Attachment entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.Attachment> Attachments { get; } = new(OpcenterApps.Defect, nameof(DEF_MS.Attachment));

    /// <summary>
    /// Queries the DCDQualityAction entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.DCDQualityAction> DCDQualityActions { get; } = new(OpcenterApps.Defect, nameof(DEF_MS.DCDQualityAction));

    /// <summary>
    /// Queries the FailureChild entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.FailureChild> FailureChilds { get; } = new(OpcenterApps.Defect, nameof(DEF_MS.FailureChild));

    /// <summary>
    /// Queries the FailureParent entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.FailureParent> FailureParents { get; } = new(OpcenterApps.Defect, nameof(DEF_MS.FailureParent));

    /// <summary>
    /// Queries the Failure entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.Failure> Failures { get; } = new(OpcenterApps.Defect, nameof(DEF_MS.Failure));

    /// <summary>
    /// Queries the GeneralQualityAction entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.GeneralQualityAction> GeneralQualityActions { get; } = new(OpcenterApps.Defect, nameof(DEF_MS.GeneralQualityAction));

    /// <summary>
    /// Queries the QualityAction entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.QualityAction> QualityActions { get; } = new(OpcenterApps.Defect, nameof(DEF_MS.QualityAction));

    /// <summary>
    /// Queries the QualitySubAction entity set.
    /// </summary>
    public static ODataEntitySet<DEF_MS.QualitySubAction> QualitySubActions { get; } = new(OpcenterApps.Defect, nameof(DEF_MS.QualitySubAction));
}
