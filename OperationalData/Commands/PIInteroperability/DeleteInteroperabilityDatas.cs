namespace Opcenter.Sdk.OperationalData.Commands.PIInteroperability;

/// <summary>
/// Deletes one or more InteroperabilityData entities.
/// </summary>
[OpcenterApp(OpcenterApps.PIInteroperability)]
public sealed class DeleteInteroperabilityDatas
    : AppCommandBase<DeleteInteroperabilityDatas, DeleteInteroperabilityDatas.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteInteroperabilityDatas(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteInteroperabilityDatas.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="ids">
        /// The list of primary key identifiers of the InteroperabilityData entities to be deleted.
        /// </param>
        public Request(List<Guid> ids)
        {
            ArgumentNullException.ThrowIfNull(ids);

            Ids = ids;
        }

        /// <summary>
        /// The list of primary key identifiers of the InteroperabilityData entities to be deleted.
        /// </summary>
        public List<Guid> Ids { get; }
    }
}
