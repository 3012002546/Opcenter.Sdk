using Opcenter.Sdk.Apps.PICore.Commands.Parameters;

namespace Opcenter.Sdk.Apps.PICore.Commands;

/// <summary>
/// Sets a Production Context for a given User.
/// </summary>
[OpcenterApp(OpcenterApps.PICore)]
public sealed class SetProductionContext
    : AppCommandBase<SetProductionContext, SetProductionContext.Request, CommandResponse>
{
    /// <summary>
    /// Creates the command with optional input for SendCommand.
    /// </summary>
    /// <param name="parameters">
    /// A typed request or an object with properties matching the request.
    /// </param>
    public SetProductionContext(object? parameters = null) : base(parameters)
    {
    }

    /// <summary>
    /// Input for the PICore App command SetProductionContext.
    /// </summary>
    public sealed class Request
    {
        /// <summary>
        /// Creates the Request payload with its required fields.
        /// </summary>
        /// <param name="application">
        /// The Opcenter Application value.
        /// </param>
        /// <param name="userName">
        /// The Opcenter UserName value.
        /// </param>
        /// <param name="element">
        /// The Opcenter Element value.
        /// </param>
        /// <param name="module">
        /// The Opcenter Module value.
        /// </param>
        /// <param name="screen">
        /// The Opcenter Screen value.
        /// </param>
        /// <param name="productionContextFields">
        /// The Opcenter ProductionContextFields value.
        /// </param>
        public Request(
            string application,
            string userName,
            string element,
            string module,
            string screen,
            List<ProductionContextFieldParameterType> productionContextFields)
        {
            ArgumentNullException.ThrowIfNull(application);
            Application = application;
            ArgumentNullException.ThrowIfNull(userName);
            UserName = userName;
            ArgumentNullException.ThrowIfNull(element);
            Element = element;
            ArgumentNullException.ThrowIfNull(module);
            Module = module;
            ArgumentNullException.ThrowIfNull(screen);
            Screen = screen;
            ArgumentNullException.ThrowIfNull(productionContextFields);
            ProductionContextFields = productionContextFields;
        }

        /// <summary>
        /// The App inside of which the Production Context applies. Maximum length is 255.
        /// </summary>
        public string Application { get; init; }

        /// <summary>
        /// The User who owns the Production Context. Maximum length is 255.
        /// </summary>
        public string UserName { get; init; }

        /// <summary>
        /// The UI Element to which the Production Context applies. Maximum length is 255.
        /// </summary>
        public string Element { get; init; }

        /// <summary>
        /// The Module to which the Production Context applies. Maximum length is 255.
        /// </summary>
        public string Module { get; init; }

        /// <summary>
        /// The UI Module (screen) to which the Production Context applies. Maximum length is 255.
        /// </summary>
        public string Screen { get; init; }

        /// <summary>
        /// The list of Production Context Fields.
        /// </summary>
        public List<ProductionContextFieldParameterType> ProductionContextFields { get; init; }
    }
}
