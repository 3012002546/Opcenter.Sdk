using ALG_MS = Opcenter.Sdk.Librarys.ALG_MS.Entities;
using ALG_OP = Opcenter.Sdk.Librarys.ALG_OP.Entities;

namespace Opcenter.Sdk.Apps;

/// <summary>
/// Entity sets published by the ApplicationLog App.
/// </summary>
public static class ApplicationLogApp
{
    /// <summary>
    /// Queries the ApplicationLogParameters entity set.
    /// </summary>
    public static ODataEntitySet<ALG_OP.ApplicationLogParameters> ApplicationLogParameters { get; } = new(OpcenterApps.ApplicationLog, nameof(ALG_OP.ApplicationLogParameters));

    /// <summary>
    /// Queries the ApplicationLog entity set.
    /// </summary>
    public static ODataEntitySet<ALG_OP.ApplicationLog> ApplicationLogs { get; } = new(OpcenterApps.ApplicationLog, nameof(ALG_OP.ApplicationLog));

    /// <summary>
    /// Queries the CleaningCondition entity set.
    /// </summary>
    public static ODataEntitySet<ALG_MS.CleaningCondition> CleaningConditions { get; } = new(OpcenterApps.ApplicationLog, nameof(ALG_MS.CleaningCondition));

    /// <summary>
    /// Queries the RuleExecution entity set.
    /// </summary>
    public static ODataEntitySet<ALG_OP.RuleExecution> RuleExecutions { get; } = new(OpcenterApps.ApplicationLog, nameof(ALG_OP.RuleExecution));

    /// <summary>
    /// Queries the Rule entity set.
    /// </summary>
    public static ODataEntitySet<ALG_MS.Rule> Rules { get; } = new(OpcenterApps.ApplicationLog, nameof(ALG_MS.Rule));

    /// <summary>
    /// Queries the Schedule entity set.
    /// </summary>
    public static ODataEntitySet<ALG_MS.Schedule> Schedules { get; } = new(OpcenterApps.ApplicationLog, nameof(ALG_MS.Schedule));
}
