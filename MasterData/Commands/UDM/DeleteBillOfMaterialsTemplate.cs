namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Deletes an existing Bill of Materials Template.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class DeleteBillOfMaterialsTemplate
    : AppCommandBase<DeleteBillOfMaterialsTemplate, DeleteBillOfMaterialsTemplate.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public DeleteBillOfMaterialsTemplate(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for DeleteBillOfMaterialsTemplate.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials Template to be deleted.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials Template to be deleted.
        /// </summary>
        public Guid Id { get; }
    }
}
