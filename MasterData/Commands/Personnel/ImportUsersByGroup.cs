namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Creates a new Person from each User belonging to the Group given in input
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class ImportUsersByGroup
    : AppCommandBase<ImportUsersByGroup, ImportUsersByGroup.Request, ImportUsersByGroup.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ImportUsersByGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ImportUsersByGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="groupId">
        /// Identifier of the Group of Users to be imported. Maximum length: 255
        /// </param>
        public Request(string groupId)
        {
            ArgumentNullException.ThrowIfNull(groupId);

            GroupId = groupId;
        }

        /// <summary>
        /// Identifier of the Group of Users to be imported. Maximum length: 255
        /// </summary>
        public string GroupId { get; }
    }

    /// <summary>
    /// The result returned by ImportUsersByGroup.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Request.
        /// </summary>
        public Guid? RequestId { get; init; }
    }
}
