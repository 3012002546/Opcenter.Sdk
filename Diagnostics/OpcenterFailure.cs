using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Opcenter.Sdk;

/// <summary>
/// Stable error classes for SDK callers and diagnostics.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OpcenterErrorCategory
{
    /// <summary>
    /// No reliable classification.
    /// </summary>
    Unknown,
    /// <summary>
    /// Network or TLS error.
    /// </summary>
    Network,
    /// <summary>
    /// Deadline exceeded.
    /// </summary>
    Timeout,
    /// <summary>
    /// Authentication failed.
    /// </summary>
    Authentication,
    /// <summary>
    /// Permission denied.
    /// </summary>
    Forbidden,
    /// <summary>
    /// Unknown endpoint or entity set.
    /// </summary>
    NotFound,
    /// <summary>
    /// Invalid request parameters.
    /// </summary>
    InvalidRequest,
    /// <summary>
    /// Response did not match the expected format.
    /// </summary>
    InvalidResponse,
    /// <summary>
    /// OP returned a business rejection.
    /// </summary>
    BusinessError,
    /// <summary>
    /// Server-side HTTP failure.
    /// </summary>
    ServerError,
    /// <summary>
    /// The caller cancelled the operation.
    /// </summary>
    Cancelled
}

/// <summary>
/// A safe error summary. Retryable is advisory and applies only to reads.
/// </summary>
public sealed record OpcenterFailure(OpcenterErrorCategory Category, int? HttpStatusCode,
    string Message, string Suggestion, bool Retryable = false, Guid? RequestId = null)
{
    /// <summary>
    /// Classifies exceptions without copying their bodies, URLs, credentials or messages.
    /// </summary>
    public static OpcenterFailure FromException(Exception error, bool readOnly = false, bool cancelled = false)
    {
        var request = error as OpcenterRequestException;
#if NETSTANDARD2_0
        var status = request?.StatusCode ?? (error.Data["StatusCode"] as HttpStatusCode?);
#else
        var status = (error as HttpRequestException)?.StatusCode;
#endif
        var code = (int?)status;
        var category = code switch
        {
            401 => OpcenterErrorCategory.Authentication,
            403 => OpcenterErrorCategory.Forbidden,
            404 => OpcenterErrorCategory.NotFound,
            408 or 504 => OpcenterErrorCategory.Timeout,
            400 when error.Data["Opcenter.Token"] is true => OpcenterErrorCategory.Authentication,
            >= 500 => OpcenterErrorCategory.ServerError,
            >= 400 => OpcenterErrorCategory.InvalidRequest,
            not null => OpcenterErrorCategory.InvalidResponse,
            _ => error switch
            {
                OperationCanceledException when cancelled => OpcenterErrorCategory.Cancelled,
                TimeoutException or OperationCanceledException => OpcenterErrorCategory.Timeout,
                HttpRequestException => OpcenterErrorCategory.Network,
                InvalidDataException or JsonException => OpcenterErrorCategory.InvalidResponse,
                ArgumentException => OpcenterErrorCategory.InvalidRequest,
                _ => OpcenterErrorCategory.Unknown
            }
        };
        var (message, suggestion) = category switch
        {
            OpcenterErrorCategory.Authentication => ("认证失败", "核对 OP 账号、密码及 OAuth 客户端配置。"),
            OpcenterErrorCategory.Forbidden => ("访问被拒绝", "核对账号在当前工厂和 App 的权限。"),
            OpcenterErrorCategory.NotFound => ("未找到接口", "核对工厂、App 和发布名称。"),
            OpcenterErrorCategory.Network => ("连接失败", "检查网络、DNS 和 TLS 信任。"),
            OpcenterErrorCategory.Timeout => ("请求超时", "检查网络和服务负载。"),
            OpcenterErrorCategory.InvalidResponse => ("响应格式不符合预期", "检查服务路径、登录页或代理响应。"),
            OpcenterErrorCategory.InvalidRequest => ("请求参数无效", "核对请求参数、字段和查询表达式。"),
            OpcenterErrorCategory.ServerError => ("OP 服务异常", "核对服务状态和服务端日志。"),
            OpcenterErrorCategory.Cancelled => ("已取消", "检查调用方的取消操作。"),
            _ => ("操作失败", "检查配置和服务端日志。")
        };
        var transient = category is OpcenterErrorCategory.Network or OpcenterErrorCategory.Timeout ||
            code is 429 or 502 or 503;
        return new(category, code, message, suggestion, readOnly && transient, request?.RequestId);
    }
}
