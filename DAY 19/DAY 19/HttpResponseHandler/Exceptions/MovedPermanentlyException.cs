namespace HttpResponseHandler.Exceptions;

public class MovedPermanentlyException : RedirectionException
{
    public MovedPermanentlyException(string url, string redirect)
        : base(301, "Moved Permanently", url, redirect,
            "The resource has permanently moved to a new URL.") { }
}