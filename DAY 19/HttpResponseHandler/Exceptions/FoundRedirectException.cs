namespace HttpResponseHandler.Exceptions;

public class FoundRedirectException : RedirectionException
{
    public FoundRedirectException(string url, string redirect)
        : base(302, "Found", url, redirect,
            "The resource is temporarily available at another URL.") { }
}