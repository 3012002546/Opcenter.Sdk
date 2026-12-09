namespace Opcenter.Sdk;

/// <summary>
/// Identifies a published Opcenter OData command and its input and result types.
/// </summary>
/// <typeparam name="TRequest">
/// The command input type.
/// </typeparam>
/// <typeparam name="TResponse">
/// The command result type.
/// </typeparam>
public sealed class CommandEndpoint<TRequest, TResponse>
    where TRequest : class
    where TResponse : CommandResponse
{
    /// <summary>
    /// Creates an endpoint for a command published by an Opcenter App.
    /// </summary>
    /// <param name="app">
    /// The App name used in the OData service path.
    /// </param>
    /// <param name="name">
    /// The published command name used in the OData service path.
    /// </param>
    public CommandEndpoint(string app, string name)
    {
        ODataRoute.ValidateSegment(app, nameof(app));
        ODataRoute.ValidateSegment(name, nameof(name));

        App = app;
        Name = name;
    }

    /// <summary>
    /// The App that publishes the command.
    /// </summary>
    public string App { get; }

    /// <summary>
    /// The published name of the command.
    /// </summary>
    public string Name { get; }
}
