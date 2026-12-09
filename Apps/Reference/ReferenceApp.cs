using UDM_RF = Opcenter.Sdk.Librarys.UDM_RF.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the Reference App.
/// </summary>
public static class ReferenceApp
{
    /// <summary>
    /// Queries the Counter entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.Counter> Counters { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.Counter));

    /// <summary>
    /// Queries the CustomPart entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.CustomPart> CustomParts { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.CustomPart));

    /// <summary>
    /// Queries the NumberingPatternEntity entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.NumberingPatternEntity> NumberingPatternEntities { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.NumberingPatternEntity));

    /// <summary>
    /// Queries the NumberingPatternEntityInfo entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.NumberingPatternEntityInfo> NumberingPatternEntityInfo { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.NumberingPatternEntityInfo));

    /// <summary>
    /// Queries the NumberingPatternParameter entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.NumberingPatternParameter> NumberingPatternParameters { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.NumberingPatternParameter));

    /// <summary>
    /// Queries the NumberingPatternPart entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.NumberingPatternPart> NumberingPatternParts { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.NumberingPatternPart));

    /// <summary>
    /// Queries the NumberingPattern entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.NumberingPattern> NumberingPatterns { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.NumberingPattern));

    /// <summary>
    /// Queries the PrefilledRegularExpression entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.PrefilledRegularExpression> PrefilledRegularExpressions { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.PrefilledRegularExpression));

    /// <summary>
    /// Queries the StateMachine entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.StateMachine> StateMachines { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.StateMachine));

    /// <summary>
    /// Queries the StatusBehaviorDefinition entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.StatusBehaviorDefinition> StatusBehaviorDefinitions { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.StatusBehaviorDefinition));

    /// <summary>
    /// Queries the StatusDefinition entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.StatusDefinition> StatusDefinitions { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.StatusDefinition));

    /// <summary>
    /// Queries the Status entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.Status> Statuses { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.Status));

    /// <summary>
    /// Queries the StatusTransitionDefinition entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.StatusTransitionDefinition> StatusTransitionDefinitions { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.StatusTransitionDefinition));

    /// <summary>
    /// Queries the StatusTransition entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.StatusTransition> StatusTransitions { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.StatusTransition));

    /// <summary>
    /// Queries the UoMDimension entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.UoMDimension> UoMDimensions { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.UoMDimension));

    /// <summary>
    /// Queries the UoMFactor entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.UoMFactor> UoMFactors { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.UoMFactor));

    /// <summary>
    /// Queries the UoM entity set.
    /// </summary>
    public static ODataEntitySet<UDM_RF.UoM> UoMs { get; } = new(OpcenterApps.Reference, nameof(UDM_RF.UoM));
}
