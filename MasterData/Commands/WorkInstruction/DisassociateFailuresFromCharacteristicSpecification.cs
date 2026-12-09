namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Disassociate a list of Failures
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class DisassociateFailuresFromCharacteristicSpecification
    : AppCommandBase<DisassociateFailuresFromCharacteristicSpecification, DisassociateFailuresFromCharacteristicSpecification.Request, DisassociateFailuresFromCharacteristicSpecification.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DisassociateFailuresFromCharacteristicSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DisassociateFailuresFromCharacteristicSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// -
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// -
        /// </summary>
        public List<Guid> Ids { get; }
    }

    /// <summary>
    /// The result returned by DisassociateFailuresFromCharacteristicSpecification.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public List<Guid>? NotDeletedIds { get; init; }
    }
}
