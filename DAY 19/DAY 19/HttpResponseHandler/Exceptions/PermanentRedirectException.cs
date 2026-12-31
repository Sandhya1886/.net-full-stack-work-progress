namespace HttpResponseHandler.Exceptions;

public class PermanentRedirectException : RedirectionException
{
    public PermanentRedirectException(string url, string redirect)
        : base(308, "Permanent Redirect", url, redirect,
            "Permanent redirect. The original HTTP method is preserved.") { }
}