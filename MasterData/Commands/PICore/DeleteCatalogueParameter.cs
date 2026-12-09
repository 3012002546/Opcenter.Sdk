namespace Opcenter.Sdk.MasterData.Commands.PICore;

/// <summary>
/// Logically deletes an existing instance of a catalog parameter.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class DeleteCatalogueParameter
    : AppCommandBase<DeleteCatalogueParameter, DeleteCatalogueParameter.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteCatalogueParameter(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteCatalogueParameter.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="parameterId">
        /// The identifier of the catalog parameter to be deleted.
        /// </param>
        public Request(Guid parameterId)
        {
            ParameterId = parameterId;
        }

        /// <summary>
        /// The identifier of the catalog parameter to be deleted.
        /// </summary>
        public Guid ParameterId { get; }
    }
}
