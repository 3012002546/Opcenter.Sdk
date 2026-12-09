using Opcenter.Sdk.OperationalData.Entitys.Types.UDM_RF.Contracts;

namespace Opcenter.Sdk.OperationalData.Commands.BPFlow;

/// <summary>
/// FOR INTERNAL USE ONLY. Exits a private Work Process Flow Element.
/// </summary>
[OpcenterApp(OpcenterApps.BPFlow)]
public sealed class ExitElement
    : AppCommandBase<ExitElement, ExitElement.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for CallCommand and SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request, an anonymous object, or an Opcenter entity with matching properties.
    /// </param>
    public ExitElement(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input parameters for ExitElement.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the request with the required Opcenter inputs.
        /// </summary>
        /// <param name="tokenId">
        /// The primary key identifier of the token of the Work Process Flow Element.
        /// </param>
        /// <param name="runNumber">
        /// A representation of the trail that led to the Token. Maximum length: 100
        /// </param>
        public Request(Guid tokenId, string runNumber)
        {
            ArgumentNullException.ThrowIfNull(runNumber);

            TokenId = tokenId;
            RunNumber = runNumber;
        }

        /// <summary>
        /// The primary key identifier of the token of the Work Process Flow Element.
        /// </summary>
        public Guid TokenId { get; }

        /// <summary>
        /// List of return valules for the parameters of the Flow Element.
        /// </summary>
        public List<ParameterValueParameterType>? ReturnValues { get; init; }

        /// <summary>
        /// A unified identifier for a chain of commands/events.
        /// </summary>
        public Guid? ChainId { get; init; }

        /// <summary>
        /// A representation of the trail that led to the Token. Maximum length: 100
        /// </summary>
        public string RunNumber { get; }
    }
}
