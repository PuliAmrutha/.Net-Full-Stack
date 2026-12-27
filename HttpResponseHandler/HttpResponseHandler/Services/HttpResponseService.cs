using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;
using HttpResponseHandler.Exceptions.Redirections;

namespace HttpResponseHandler.Services;

public class HttpResponseService
{
    private static int totalRequests;
    private static int successfulResponses;
    private static int redirectionResponses;
    private static int clientErrors;
    private static int serverErrors;

    private readonly List<RequestHistoryItem> history = new();

    private const string DefaultUrl = "/api/resource";

    public IReadOnlyList<RequestHistoryItem> GetHistory() => history.AsReadOnly();

    public ApiResponse ProcessRequest(int statusCode, string? requestUrl = null)
    {
        string url = string.IsNullOrWhiteSpace(requestUrl) ? DefaultUrl : requestUrl;
        totalRequests++;

        try
        {
            ApiResponse response = HandleResponse(statusCode, url);
            Record(url, response.StatusCode, response.StatusName, CategoryFor(statusCode), response.Message);
            return response;
        }
        catch (HttpResponseException ex)
        {
            Record(url, ex.StatusCode, ex.StatusName, CategoryFor(ex.StatusCode), ex.Message);
            throw;
        }
        finally
        {
            Console.WriteLine("\nRequest execution completed.");
            Console.WriteLine($"Request execution timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Total processed requests: {totalRequests}");
        }
    }

    public ApiResponse HandleResponse(int statusCode, string requestUrl)
    {
        switch (statusCode)
        {
            case 200: return Success(200, "OK", "Request processed successfully.", new { Resource = "Sample profile data" });
            case 201: return Success(201, "Created", "Resource created successfully.", new { Id = 101 });
            case 202: return Success(202, "Accepted", "Request accepted for processing.", null);
            case 204: return Success(204, "No Content", "Request successful; there is no response content.", null);

            case 301: throw new MovedPermanentlyException(requestUrl, "/api/v2/resource");
            case 302: throw new FoundRedirectException(requestUrl, "/api/new-resource");
            case 303: throw new SeeOtherException(requestUrl, "/api/result");
            case 304:
                return Success(304, "Not Modified", "Resource has not changed. Reusing the cached response.", "Cached resource data");
            case 307: throw new TemporaryRedirectException(requestUrl, "/api/temporary-resource");
            case 308: throw new PermanentRedirectException(requestUrl, "/api/permanent-resource");

            case 400: throw new BadRequestException(requestUrl);
            case 401: throw new UnauthorizedException(requestUrl);
            case 403: throw new ForbiddenException(requestUrl);
            case 404: throw new NotFoundException(requestUrl);
            case 405: throw new MethodNotAllowedException(requestUrl);
            case 408: throw new RequestTimeoutException(requestUrl);
            case 409: throw new ConflictException(requestUrl);
            case 422: throw new UnprocessableContentException(requestUrl);
            case 429: throw new TooManyRequestsException(requestUrl);

            case 500: throw new InternalServerErrorException(requestUrl);
            case 501: throw new HttpResponseHandler.Exceptions.ServerErrors.NotImplementedException(requestUrl);
            case 502: throw new BadGatewayException(requestUrl);
            case 503: throw new ServiceUnavailableException(requestUrl);
            case 504: throw new GatewayTimeoutException(requestUrl);

            default:
                throw new ArgumentOutOfRangeException(nameof(statusCode), statusCode,
                    "Unsupported HTTP status code.");
        }
    }

    public void ValidateRequest(bool isValid)
    {
        if (!isValid) throw new BadRequestException("/api/registration");
    }

    public void AuthenticateUser(bool hasValidToken)
    {
        if (!hasValidToken) throw new UnauthorizedException("/api/login");
    }

    public void AuthorizeUser(bool isAdmin)
    {
        if (!isAdmin) throw new ForbiddenException("/api/admin/dashboard");
    }

    public string FindResource(int resourceId)
    {
        if (resourceId <= 0 || resourceId != 1)
            throw new NotFoundException($"/api/resource/{resourceId}");
        return "Sample resource found";
    }

    public RedirectionException RedirectRequest(int statusCode, string originalUrl, string redirectUrl)
    {
        return statusCode switch
        {
            301 => new MovedPermanentlyException(originalUrl, redirectUrl),
            302 => new FoundRedirectException(originalUrl, redirectUrl),
            303 => new SeeOtherException(originalUrl, redirectUrl),
            307 => new TemporaryRedirectException(originalUrl, redirectUrl),
            308 => new PermanentRedirectException(originalUrl, redirectUrl),
            _ => throw new ArgumentOutOfRangeException(nameof(statusCode), "Not a supported redirect code.")
        };
    }

    public void DisplayResponse(ApiResponse response)
    {
        Console.WriteLine("\n========== HTTP RESPONSE ==========");
        Console.WriteLine($"Status Code : {response.StatusCode}");
        Console.WriteLine($"Status Name : {response.StatusName}");
        Console.WriteLine($"Message     : {response.Message}");
        Console.WriteLine($"Data        : {response.Data?.ToString() ?? "null"}");
        Console.WriteLine($"Timestamp   : {response.Timestamp:yyyy-MM-dd HH:mm:ss}");
    }

    public (int TotalRequests, int SuccessfulResponses, int RedirectionResponses,
            int ClientSideErrors, int ServerSideErrors) GetResponseStatistics()
    {
        return (totalRequests, successfulResponses, redirectionResponses, clientErrors, serverErrors);
    }

    private static ApiResponse Success(int code, string name, string message, object? data)
    {
        return new ApiResponse(code, name, message, data, DateTime.Now);
    }

    private void Record(string url, int code, string name, string category, string message)
    {
        switch (category)
        {
            case "Success": successfulResponses++; break;
            case "Redirection": redirectionResponses++; break;
            case "Client Error": clientErrors++; break;
            case "Server Error": serverErrors++; break;
        }

        history.Add(new RequestHistoryItem(url, code, name, category, message, DateTime.Now));
    }

    private static string CategoryFor(int code) => code switch
    {
        >= 200 and <= 299 => "Success",
        >= 300 and <= 399 => "Redirection",
        >= 400 and <= 499 => "Client Error",
        >= 500 and <= 599 => "Server Error",
        _ => "Unsupported"
    };
}
