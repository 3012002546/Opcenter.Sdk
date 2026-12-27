namespace Opcenter.Sdk;

/// <summary>
/// Result of one connection probe stage. Skipped stages are represented by a null step.
/// </summary>
public sealed record OpcenterCheckStep(bool Succeeded, long DurationMs, int? EntityCount = null,
    int? ReturnedCount = null);

/// <summary>
/// Read-only connection report. Authentication is null when the caller supplies authentication.
/// </summary>
public sealed record OpcenterConnectionResult(bool Succeeded, string App, string? Entity,
    DateTimeOffset CheckedAtUtc, long TotalDurationMs, OpcenterCheckStep? Authentication,
    OpcenterCheckStep? Metadata, OpcenterCheckStep? Query, OpcenterFailure? Failure);
