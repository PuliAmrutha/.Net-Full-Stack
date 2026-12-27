namespace HttpResponseHandler.Exceptions.Redirections;

public class FoundRedirectException : RedirectionException
{
    public FoundRedirectException(string requestUrl, string redirectUrl)
        : base(302, "Found", requestUrl, redirectUrl, "The requested resource has moved to a new location.") { }
}
