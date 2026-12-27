using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Exceptions.ClientErrors;

public class ClientErrorException : HttpResponseException
{
    public ClientErrorException(int code, string name, string url, string message)
        : base(code, name, url, message) { }
}
