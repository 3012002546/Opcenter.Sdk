namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Unfreezes a specific instance of Label Type, and all its child relations.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class UnfreezeLabelType
    : AppCommandBase<UnfreezeLabelType, UnfreezeLabelType.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnfreezeLabelType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnfreezeLabelType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Label Type to be unfrozen.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Label Type to be unfrozen.
        /// </summary>
        public Guid Id { get; }
    }
}
