using Opcenter.Sdk.OperationalData.Entitys.Types.APSInterface_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.APSInterface;

/// <summary>
/// This Command is called by the APS system to inform that one or more Work Orders have been selected to
/// start the scheduling process.
/// </summary>
[OpcenterApp(OpcenterApps.APSInterface)]
public sealed class SetInScheduling
    : AppCommandBase<SetInScheduling, SetInScheduling.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetInScheduling(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetInScheduling.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="nIds">
        /// The list of Work Orders natural key identifiers.
        /// </param>
        public Request(NIdsParameterType nIds)
        {
            ArgumentNullException.ThrowIfNull(nIds);

            NIds = nIds;
        }

        /// <summary>
        /// The list of Work Orders natural key identifiers.
        /// </summary>
        public NIdsParameterType NIds { get; }
    }
}
