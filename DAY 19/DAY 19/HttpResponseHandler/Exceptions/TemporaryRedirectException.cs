namespace HttpResponseHandler.Exceptions;

public class TemporaryRedirectException : RedirectionException
{
    public TemporaryRedirectException(string url, string redirect)
        : base(307, "Temporary Redirect", url, redirect,
            "Temporary redirect. The original HTTP method is preserved.") { }
}