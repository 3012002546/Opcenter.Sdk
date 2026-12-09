namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// Skips the execution of Work Process Flow Element.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class SkipElement
    : AppCommandBase<SkipElement, SkipElement.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SkipElement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SkipElement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="tokenId">
        /// The primary key identifier of the token of the Work Process Flow Element.
        /// </param>
        public Request(Guid tokenId)
        {
            TokenId = tokenId;
        }

        /// <summary>
        /// The primary key identifier of the token of the Work Process Flow Element.
        /// </summary>
        public Guid TokenId { get; }

        /// <summary>
        /// The list of the natural key identifier of the Sequence Flow Element that will be activated.
        /// </summary>
        public List<string>? SelectedSequenceFlows { get; init; }

        /// <summary>
        /// A unified identifier for a chain of commands/events.
        /// </summary>
        public Guid? ChainId { get; init; }
    }
}
