namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Removes the setting as Current from a Characteristic Representation.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class UnsetCurrentCharacteristicRepresentation
    : AppCommandBase<UnsetCurrentCharacteristicRepresentation, UnsetCurrentCharacteristicRepresentation.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetCurrentCharacteristicRepresentation(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetCurrentCharacteristicRepresentation.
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
