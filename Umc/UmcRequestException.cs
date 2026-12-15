using System.Net;

namespace Opcenter.Sdk.Umc;

/// <summary>
/// Reports a rejected UMC request and preserves any UMC result code.
/// </summary>
public sealed class UmcRequestException : HttpRequestException
{
    internal UmcRequestException(HttpStatusCode statusCode, int? resultCode)
#if NETSTANDARD2_0
        : base(GetMessage(statusCode, resultCode))
#else
        : base(GetMessage(statusCode, resultCode), null, statusCode)
#endif
    {
#if NETSTANDARD2_0
        StatusCode = statusCode;
#endif
        ResultCode = resultCode;
    }

    /// <summary>
    /// The UMC result code, when the response included one.
    /// </summary>
    public int? ResultCode { get; }

#if NETSTANDARD2_0
    /// <summary>
    /// Gets the HTTP response status when available.
    /// </summary>
    public HttpStatusCode? StatusCode { get; }
#endif

    private static string GetMessage(HttpStatusCode statusCode, int? resultCode)
    {
        var message = resultCode.HasValue
            ? $"UMC request failed with HTTP {(int)statusCode} and result code {resultCode}."
            : $"UMC request failed with HTTP {(int)statusCode} ({statusCode}).";

        // UMC 2.9 SP3 Service Layer API Developer Manual, UMC APIs Error Codes.
        var reason = resultCode switch
        {
            1 => "UMC reported a general error.",
            2 => "The UMC account is locked.",
            3 => "The UMC account is disabled.",
            4 => "The UMC user name or password is incorrect.",
            5 => "The password violates the UMC account policy.",
            6 => "The UMC password must be changed.",
            7 => "The UMC password has expired.",
            10 => "The UMC operation failed.",
            11 => "The UMC object is already locked.",
            12 => "UMC reported a communication error.",
            16 => "The requested UMC operation is not implemented.",
            25 => "The UMC user is not allowed to change the password.",
            32 => "The UMC user does not exist.",
            33 => "The UMC account has no expiration date.",
            34 => "The UMC authentication ticket has expired.",
            39 => "The UMC account has expired.",
            48 => "The UMC session has expired.",
            288 => "The password does not meet the UMC minimum length requirement.",
            336 or 338 => "The UMC account lacks the function right required for this operation.",
            340 => "UMC could not change the password.",
            358 => "The UMC login token is invalid.",
            359 => "UMC does not allow this authentication method for login.",
            _ => null
        };

        return reason is null ? message : $"{message} {reason}";
    }
}
