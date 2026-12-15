#if NET6_0_OR_GREATER
// Standard consumers encode the SDK's IsExternalInit in setter signatures.
// Resolve that reference to the BCL type when a .NET 6 host selects this DLL.
[assembly: System.Runtime.CompilerServices.TypeForwardedTo(typeof(System.Runtime.CompilerServices.IsExternalInit))]
#elif NETSTANDARD2_0
// Existing generated contracts use only the static ThrowIfNull API. The exception
// thrown by the shim must remain the BCL System.ArgumentNullException.
global using ArgumentNullException = Opcenter.Sdk.NullGuard;

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }

    [AttributeUsage(AttributeTargets.Parameter)]
    internal sealed class CallerArgumentExpressionAttribute : Attribute
    {
        public CallerArgumentExpressionAttribute(string parameterName) => ParameterName = parameterName;

        public string ParameterName { get; }
    }
}

namespace System.Diagnostics.CodeAnalysis
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = true)]
    internal sealed class MemberNotNullWhenAttribute : Attribute
    {
        public MemberNotNullWhenAttribute(bool returnValue, params string[] members)
        {
            ReturnValue = returnValue;
            Members = members;
        }

        public bool ReturnValue { get; }

        public string[] Members { get; }
    }
}

namespace Opcenter.Sdk
{
    // SendAsync uses ResponseContentRead and event capture calls LoadIntoBufferAsync.
    // These overloads therefore read already buffered content.
    internal static class BufferedContent
    {
        internal static Task<Stream> ReadAsStreamAsync(this HttpContent content, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            return content.ReadAsStreamAsync();
        }

        internal static Task<string> ReadAsStringAsync(this HttpContent content, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            return content.ReadAsStringAsync();
        }
    }

    internal static class NullGuard
    {
        internal static void ThrowIfNull(object? value,
            [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string? name = null)
        {
            if (value is null)
            {
                throw new System.ArgumentNullException(name);
            }
        }
    }
}
#endif
