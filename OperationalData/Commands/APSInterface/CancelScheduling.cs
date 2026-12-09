namespace Opcenter.Sdk.OperationalData.Commands.APSInterface;

/// <summary>
/// This Command is called by the APS system if the scheduling activity gets cancelled.
/// </summary>
[OpcenterApp(OpcenterApps.APSInterface)]
public sealed class CancelScheduling
    : AppCommandBase<CancelScheduling, CancelScheduling.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CancelScheduling(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CancelScheduling.
    /// </summary>
    public sealed class Request
    {
    }
}
