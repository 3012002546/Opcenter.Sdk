namespace Opcenter.Sdk.MasterData.Commands.Personnel;

/// <summary>
/// Sets the value of CanViewUnsegregatedData field.
/// </summary>
[OpcenterApp(OpcenterApps.Personnel)]
public sealed class SetCanViewUnsegregatedData
    : AppCommandBase<SetCanViewUnsegregatedData, SetCanViewUnsegregatedData.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetCanViewUnsegregatedData(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetCanViewUnsegregatedData.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="personId">
        /// The primary key identifier of the Person.
        /// </param>
        /// <param name="canViewUnsegregatedData">
        /// Boolean indicating if the Person can view unsegregated data.
        /// </param>
        public Request(Guid personId, bool canViewUnsegregatedData)
        {
            PersonId = personId;
            CanViewUnsegregatedData = canViewUnsegregatedData;
        }

        /// <summary>
        /// The primary key identifier of the Person.
        /// </summary>
        public Guid PersonId { get; }

        /// <summary>
        /// Boolean indicating if the Person can view unsegregated data.
        /// </summary>
        public bool CanViewUnsegregatedData { get; }
    }
}
