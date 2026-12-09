namespace Opcenter.Sdk.Apps.Search.Commands.Parameters;

/// <summary>
/// Use this parameter type to add information to a search request. It may be used by the subscribers
/// to the SearchRequested event to further refine the search.
/// </summary>
public sealed class Context
{
    /// <summary>
    /// Creates the Context payload with its required fields.
    /// </summary>
    /// <param name="user">
    /// The Opcenter User value.
    /// </param>
    /// <param name="workstation">
    /// The Opcenter Workstation value.
    /// </param>
    /// <param name="device">
    /// The Opcenter Device value.
    /// </param>
    public Context(string user, string workstation, string device)
    {
        ArgumentNullException.ThrowIfNull(user);
        User = user;
        ArgumentNullException.ThrowIfNull(workstation);
        Workstation = workstation;
        ArgumentNullException.ThrowIfNull(device);
        Device = device;
    }

    /// <summary>
    /// The identifier of the User that has initiated the search request. Maximum length is 255.
    /// </summary>
    public string User { get; init; }

    /// <summary>
    /// The name of the Workstation where the search request has been initiated. Maximum length is 255.
    /// </summary>
    public string Workstation { get; init; }

    /// <summary>
    /// An identifier of the device that has initiated the search request. It may be the device name
    /// or its type. Maximum length is 255.
    /// </summary>
    public string Device { get; init; }

    /// <summary>
    /// Allows switching between subsequent sets of data: in conjunction with PageSize it indicates
    /// how many Hits must be skipped because they have already been returned in previous execution of
    /// the event handler, for the same search request.
    /// </summary>
    public int? PageNumber { get; init; }

    /// <summary>
    /// Defines the maximum allowed number of Hits for each search request.
    /// </summary>
    public int? PageSize { get; init; }

    /// <summary>
    /// The Envelope the SearchRequested event will be fired with. You can configure the system in
    /// order to execute the business logic associated with the specified event handler only if
    /// certain conditions on the Envelope are satisfied.
    /// </summary>
    public Envelope? Envelope { get; init; }

    /// <summary>
    /// The originator which initiates the search request. Maximum length is 255.
    /// </summary>
    public string? Source { get; init; }
}
