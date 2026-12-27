namespace HttpResponseHandler.Exceptions.Redirections;

public class PermanentRedirectException : RedirectionException
{
    public PermanentRedirectException(string requestUrl, string redirectUrl)
        : base(308, "Permanent Redirect", requestUrl, redirectUrl, "The requested resource has moved to a new location. The original HTTP method is preserved.") { }
}
