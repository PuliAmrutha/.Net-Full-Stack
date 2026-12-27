namespace HttpResponseHandler.Exceptions.Redirections;

public class TemporaryRedirectException : RedirectionException
{
    public TemporaryRedirectException(string requestUrl, string redirectUrl)
        : base(307, "Temporary Redirect", requestUrl, redirectUrl, "The requested resource has moved to a new location. The original HTTP method is preserved.") { }
}
