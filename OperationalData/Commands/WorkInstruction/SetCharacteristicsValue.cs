using Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// Set the characteristics values after acquire button
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class SetCharacteristicsValue
    : AppCommandBase<SetCharacteristicsValue, SetCharacteristicsValue.Request, SetCharacteristicsValue.Response>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetCharacteristicsValue(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetCharacteristicsValue.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="runtimeCharReprValues">
        /// The Runtime Characteristic Representation Values.
        /// </param>
        public Request(
            List<Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts.RuntimeCharValueType> runtimeCharReprValues)
        {
            ArgumentNullException.ThrowIfNull(runtimeCharReprValues);

            RuntimeCharReprValues = runtimeCharReprValues;
        }

        /// <summary>
        /// The Runtime Characteristic Representation Values.
        /// </summary>
        public List<RuntimeCharValueType> RuntimeCharReprValues { get; }
    }

    /// <summary>
    /// The result returned by SetCharacteristicsValue.
    /// </summary>
    public sealed class Response : CommandResponse
    {
        /// <summary>
        /// -
        /// </summary>
        public List<string>? ErrorMessages { get; init; }
    }
}
