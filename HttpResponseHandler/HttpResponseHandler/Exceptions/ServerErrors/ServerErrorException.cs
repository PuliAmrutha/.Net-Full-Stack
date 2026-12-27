using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Exceptions.ServerErrors;

public class ServerErrorException : HttpResponseException
{
    public ServerErrorException(int code, string name, string url, string message)
        : base(code, name, url, message) { }
}
