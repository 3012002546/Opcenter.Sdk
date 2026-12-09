using Opcenter.Sdk.OperationalData.Entitys.Types.CHR_OP.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.WorkInstruction;

/// <summary>
/// It will set the Characteristic Specification Acquisition behaviour.
/// </summary>
[OpcenterApp(OpcenterApps.WorkInstruction)]
public sealed class SetCharacteristicSpecificationAcquisitionBehavior
    : AppCommandBase<SetCharacteristicSpecificationAcquisitionBehavior, SetCharacteristicSpecificationAcquisitionBehavior.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public SetCharacteristicSpecificationAcquisitionBehavior(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for SetCharacteristicSpecificationAcquisitionBehavior.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="items">
        /// The list of runtime Characteristic Representation items you want to define as Semi-Automatic.
        /// </param>
        public Request(List<AcquisitionParameterType> items)
        {
            ArgumentNullException.ThrowIfNull(items);

            Items = items;
        }

        /// <summary>
        /// The list of runtime Characteristic Representation items you want to define as Semi-Automatic.
        /// </summary>
        public List<AcquisitionParameterType> Items { get; }
    }
}
