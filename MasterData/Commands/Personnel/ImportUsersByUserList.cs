using Opcenter.Sdk.MasterData.Entitys.Types.PRM_MS.Contracts;

namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Creates a new Person for each User in input List
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class ImportUsersByUserList
    : AppCommandBase<ImportUsersByUserList, ImportUsersByUserList.Request, ImportUsersByUserList.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ImportUsersByUserList(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ImportUsersByUserList.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="userList">
        /// Users to be imported.
        /// </param>
        public Request(List<UserInfoParameterType> userList)
        {
            ArgumentNullException.ThrowIfNull(userList);

            UserList = userList;
        }

        /// <summary>
        /// Users to be imported.
        /// </summary>
        public List<UserInfoParameterType> UserList { get; }
    }

    /// <summary>
    /// The result returned by ImportUsersByUserList.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// Identifier of the Request.
        /// </summary>
        public Guid? RequestId { get; init; }
    }
}
