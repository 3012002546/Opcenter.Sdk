namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Updates a Person Group.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class UpdatePersonGroup
    : AppCommandBase<UpdatePersonGroup, UpdatePersonGroup.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UpdatePersonGroup(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UpdatePersonGroup.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Person Group to be updated.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Person Group to be updated.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// The Name of Person Group tp be updated. Maximum length: 255
        /// </summary>
        public string? Name { get; init; }

        /// <summary>
        /// The Description of PersonGroup to be updated. Maximum length: 255
        /// </summary>
        public string? Description { get; init; }
    }
}
