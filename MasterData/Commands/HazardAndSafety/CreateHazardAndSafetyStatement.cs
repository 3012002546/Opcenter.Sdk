namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Creates a Hazard And Safety Statement.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class CreateHazardAndSafetyStatement
    : AppCommandBase<CreateHazardAndSafetyStatement, CreateHazardAndSafetyStatement.Request, CreateHazardAndSafetyStatement.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public CreateHazardAndSafetyStatement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for CreateHazardAndSafetyStatement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nId">
        /// The natural identifier of the Hazard And Safety Statement. Maximum length: 255
        /// </param>
        public Request(string nId)
        {
            ArgumentNullException.ThrowIfNull(nId);

            NId = nId;
        }

        /// <summary>
        /// The natural identifier of the Hazard And Safety Statement. Maximum length: 255
        /// </summary>
        public string NId { get; }

        /// <summary>
        /// The name of the Hazard And Safety Statement. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The additional information about the Hazard And Safety Statement. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }

    /// <summary>
    /// The result returned by CreateHazardAndSafetyStatement.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// The primary key identifier of the HazardAndSafetyStatement.
        /// </summary>
        public Guid? HazardAndSafetyStatementId { get; init; }
    }
}
