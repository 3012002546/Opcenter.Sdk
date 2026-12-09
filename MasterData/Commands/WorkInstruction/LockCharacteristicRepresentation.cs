namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Locks the Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class LockCharacteristicRepresentation
    : AppCommandBase<LockCharacteristicRepresentation, LockCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public LockCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for LockCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="chrReprId">
        /// -
        /// </param>
        public Request(Guid chrReprId)
        {
            ChrReprId = chrReprId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid ChrReprId { get; }
    }
}
