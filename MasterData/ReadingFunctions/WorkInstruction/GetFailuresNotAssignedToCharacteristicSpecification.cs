namespace Opcenter.Sdk.MasterData.ReadingFunctions.WorkInstruction;

/// <summary>
/// Calls the GetFailuresNotAssignedToCharacteristicSpecification Reading Function in the WorkInstruction App.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class GetFailuresNotAssignedToCharacteristicSpecification
    : ReadingFunctionBase<GetFailuresNotAssignedToCharacteristicSpecification, GetFailuresNotAssignedToCharacteristicSpecification.Request, GetFailuresNotAssignedToCharacteristicSpecification.Response>
{
    private GetFailuresNotAssignedToCharacteristicSpecification()
    {
    }

    /// <summary>
    /// Input parameters for GetFailuresNotAssignedToCharacteristicSpecification.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="characteristicSpecificationId">
        /// -
        /// </param>
        public Request(Guid characteristicSpecificationId)
        {
            CharacteristicSpecificationId = characteristicSpecificationId;
        }

        /// <summary>
        /// -
        /// </summary>
        public Guid CharacteristicSpecificationId { get; }
    }

    /// <summary>
    /// One record returned by GetFailuresNotAssignedToCharacteristicSpecification.
    /// </summary>
    public sealed class Response
    {
        /// <summary>
        /// -
        /// </summary>
        public Guid? Id { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? NId { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Description { get; init; }

        /// <summary>
        /// - Maximum length: 255
        /// </summary>
        public string? Revision { get; init; }
    }
}
