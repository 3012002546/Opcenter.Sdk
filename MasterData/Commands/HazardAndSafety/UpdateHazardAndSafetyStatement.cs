namespace Opcenter.Sdk.MasterData.Commands.HazardAndSafety;

/// <summary>
/// Updates an existing Hazard And Safety Statement.
/// </summary>
[OpcenterApp(OpcenterApps.HazardAndSafety)]
public sealed class UpdateHazardAndSafetyStatement
    : AppCommandBase<UpdateHazardAndSafetyStatement, UpdateHazardAndSafetyStatement.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdateHazardAndSafetyStatement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdateHazardAndSafetyStatement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Hazard And Safety Statement to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Hazard And Safety Statement to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The name of the Hazard And Safety Statement to be updated. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The additional information about the Hazard And Safety Statement to be updated. Maximum length:
        /// 255
        /// </summary>
        public string? Description { get; init; }
    }
}
