namespace Opcenter.Sdk.MasterData.Commands.WorkInstruction;

/// <summary>
/// Calls the AssociateFailuresWithCharacteristicSpecification public command in the WorkInstruction App.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class AssociateFailuresWithCharacteristicSpecification
    : AppCommandBase<AssociateFailuresWithCharacteristicSpecification, AssociateFailuresWithCharacteristicSpecification.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public AssociateFailuresWithCharacteristicSpecification(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for AssociateFailuresWithCharacteristicSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="failureIds">
        /// -
        /// </param>
        /// <param name="characteristicSpecificationId">
        /// -
        /// </param>
        public Request(List<Guid> failureIds, Guid characteristicSpecificationId)
        {
            ArgumentNullException.ThrowIfNull(failureIds);

            FailureIds = failureIds;
            CharacteristicSpecificationId = characteristicSpecificationId;
        }

        /// <summary>
        /// -
        /// </summary>
        public List<Guid> FailureIds { get; }

        /// <summary>
        /// -
        /// </summary>
        public Guid CharacteristicSpecificationId { get; }
    }
}
