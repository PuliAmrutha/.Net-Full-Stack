namespace HttpResponseHandler.Exceptions.Redirections;

public class SeeOtherException : RedirectionException
{
    public SeeOtherException(string requestUrl, string redirectUrl)
        : base(303, "See Other", requestUrl, redirectUrl, "The requested resource has moved to a new location.") { }
}
