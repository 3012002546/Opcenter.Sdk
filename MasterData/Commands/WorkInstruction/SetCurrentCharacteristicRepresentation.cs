namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Set the Characteristic Representation as the one to be used.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class SetCurrentCharacteristicRepresentation
    : AppCommandBase<SetCurrentCharacteristicRepresentation, SetCurrentCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetCurrentCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetCurrentCharacteristicRepresentation.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="chrReprId">
        /// Identifier of the Characteristic Representation.
        /// </param>
        public Request(Guid chrReprId)
        {
            ChrReprId = chrReprId;
        }

        /// <summary>
        /// Identifier of the Characteristic Representation.
        /// </summary>
        public Guid ChrReprId { get; }
    }
}
