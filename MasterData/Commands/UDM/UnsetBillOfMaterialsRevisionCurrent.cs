namespace Opcenter.Sdk.MasterData.Commands.UDM;

/// <summary>
/// Removes the setting as Current from a Bill of Materials revision.
/// </summary>
[OpcenterApp(OpcenterApps.UDM)]
public sealed class UnsetBillOfMaterialsRevisionCurrent
    : AppCommandBase<UnsetBillOfMaterialsRevisionCurrent, UnsetBillOfMaterialsRevisionCurrent.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public UnsetBillOfMaterialsRevisionCurrent(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for UnsetBillOfMaterialsRevisionCurrent.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="id">
        /// The primary key identifier of the Bill of Materials.
        /// </param>
        public Request(Guid id)
        {
            Id = id;
        }

        /// <summary>
        /// The primary key identifier of the Bill of Materials.
        /// </summary>
        public Guid Id { get; }
    }
}
