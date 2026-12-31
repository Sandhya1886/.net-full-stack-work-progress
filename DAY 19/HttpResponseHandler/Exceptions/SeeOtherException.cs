namespace HttpResponseHandler.Exceptions;

public class SeeOtherException : RedirectionException
{
    public SeeOtherException(string url, string redirect)
        : base(303, "See Other", url, redirect,
            "See the resource at the specified URL using a GET request.") { }
}