using Opcenter.Sdk.Librarys.CHR_OP.Entities;

namespace Opcenter.Sdk.Librarys.Sampling_OP.Facets;

/// <summary>
/// The RecurringTimer facet published by Sampling_OP for InspectionOrderOperation.
/// </summary>
public interface IRecurringTimer : IInspectionOrderOperationFacet
{
    /// <summary>
    /// The identifier of Timer.
    /// </summary>
    Guid? TimerId { get; }

    /// <summary>
    /// The name of the App for which the Timer is used for. Maximum length: 255
    /// </summary>
    string? TimerAppName { get; }

    /// <summary>
    /// The group name of the Timer. Maximum length: 255
    /// </summary>
    string? TimerGroupName { get; }

    /// <summary>
    /// The unique name of the Timer. Maximum length: 255
    /// </summary>
    string? TimerUniqueName { get; }

    /// <summary>
    /// The start date for the Timer.
    /// </summary>
    DateTimeOffset? TimerStartDate { get; }

    /// <summary>
    /// The end date of the Timer
    /// </summary>
    DateTimeOffset? TimerEndDate { get; }
}

/// <summary>
/// The Sampling_OP extension of InspectionOrderOperation.
/// </summary>
public sealed class RecurringTimer : InspectionOrderOperationFacet, IRecurringTimer
{
    /// <inheritdoc />
    public Guid? TimerId { get; set; }

    /// <inheritdoc />
    public string? TimerAppName { get; set; }

    /// <inheritdoc />
    public string? TimerGroupName { get; set; }

    /// <inheritdoc />
    public string? TimerUniqueName { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? TimerStartDate { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? TimerEndDate { get; set; }
}
