namespace Opcenter.Sdk.MasterData.Commands.Label;

/// <summary>
/// Freezes an instance of a Label Type, and its child relations.
/// </summary>
[OpcenterApp(OpcenterApps.Label)]
public sealed class FreezeLabelType
    : AppCommandBase<FreezeLabelType, FreezeLabelType.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public FreezeLabelType(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for FreezeLabelType.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Label Type to be frozen.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Label Type to be frozen.
        /// </summary>
        public Guid Id { get; }
    }
}
