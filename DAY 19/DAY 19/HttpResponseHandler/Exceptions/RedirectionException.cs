namespace HttpResponseHandler.Exceptions;

public class RedirectionException : HttpResponseException
{
    public string RedirectUrl { get; }

    public RedirectionException(
        int code, string name, string requestUrl,
        string redirectUrl, string message)
        : base(code, name, requestUrl, message)
    {
        RedirectUrl = redirectUrl;
    }
}