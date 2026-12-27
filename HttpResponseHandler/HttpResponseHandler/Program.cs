using HttpResponseHandler.Services;
using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;
using HttpResponseHandler.Exceptions.Redirections;

namespace HttpResponseHandler;

internal class Program
{
    private static readonly HttpResponseService service = new();

    private static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       HTTP RESPONSE HANDLING SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Simulate Successful Response");
            Console.WriteLine("2. Simulate Redirection Response");
            Console.WriteLine("3. Simulate Client-Side Error");
            Console.WriteLine("4. Simulate Server-Side Error");
            Console.WriteLine("5. Enter Custom HTTP Status Code");
            Console.WriteLine("6. Display Request History");
            Console.WriteLine("7. Display Response Statistics");
            Console.WriteLine("8. Exit");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            try
            {
                switch (choice)
                {
                    case 1:
                        ProcessCategory("Successful", new[] { 200, 201, 202, 204 });
                        break;
                    case 2:
                        ProcessCategory("Redirection", new[] { 301, 302, 303, 304, 307, 308 });
                        break;
                    case 3:
                        ProcessCategory("Client-side error", new[] { 400, 401, 403, 404, 405, 408, 409, 422, 429 });
                        break;
                    case 4:
                        ProcessCategory("Server-side error", new[] { 500, 501, 502, 503, 504 });
                        break;
                    case 5:
                        Console.Write("Enter HTTP status code: ");
                        if (int.TryParse(Console.ReadLine(), out int code))
                            ProcessCode(code);
                        else
                            Console.WriteLine("Invalid status code.");
                        break;
                    case 6:
                        DisplayHistory();
                        break;
                    case 7:
                        DisplayStatistics();
                        break;
                    case 8:
                        running = false;
                        Console.WriteLine("Exiting application. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid menu choice.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected menu error: {ex.Message}");
            }
        }
    }

    private static void ProcessCategory(string category, int[] codes)
    {
        Console.WriteLine($"\nAvailable {category} status codes: {string.Join(", ", codes)}");
        Console.Write("Select a status code: ");
        if (int.TryParse(Console.ReadLine(), out int code) && codes.Contains(code))
            ProcessCode(code);
        else
            Console.WriteLine("That status code is not in the selected category.");
    }

    private static void ProcessCode(int code)
    {
        string url = code switch
        {
            401 => "/api/login",
            403 => "/api/admin/dashboard",
            404 => "/api/resource/999",
            409 => "/api/register",
            422 => "/api/registration",
            429 => "/api/search",
            503 => "/api/reports",
            _ => "/api/resource"
        };

        try
        {
            ApiResponse response = service.ProcessRequest(code, url);
            service.DisplayResponse(response);
        }
        catch (UnauthorizedException ex) when (ex.StatusCode == 401)
        {
            DisplayException("AUTHENTICATION ERROR", ex);
        }
        catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
        {
            DisplayException("RATE LIMIT ERROR", ex);
        }
        catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
        {
            DisplayException("TEMPORARY SERVER FAILURE", ex);
        }
        catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
        {
            DisplayException("GATEWAY TIMEOUT", ex);
        }
        catch (RedirectionException ex)
        {
            Console.WriteLine("\n========== REDIRECTION RESPONSE ==========");
            Console.WriteLine($"Original URL : {ex.RequestUrl}");
            Console.WriteLine($"Redirect URL : {ex.RedirectUrl}");
            Console.WriteLine($"Status Code  : {ex.StatusCode}");
            Console.WriteLine($"Status Name  : {ex.StatusName}");
            Console.WriteLine($"Message      : {ex.Message}");
        }
        catch (ClientErrorException ex)
        {
            DisplayException("CLIENT-SIDE ERROR", ex);
        }
        catch (ServerErrorException ex)
        {
            DisplayException("SERVER-SIDE ERROR", ex);
        }
        catch (HttpResponseException ex)
        {
            DisplayException("HTTP RESPONSE ERROR", ex);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"\nUnsupported status code: {ex.ActualValue}. {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"General error: {ex.Message}");
        }
    }

    private static void DisplayException(string heading, HttpResponseException ex)
    {
        Console.WriteLine($"\n========== {heading} ==========");
        Console.WriteLine($"Request URL : {ex.RequestUrl}");
        Console.WriteLine($"Status Code : {ex.StatusCode}");
        Console.WriteLine($"Status Name : {ex.StatusName}");
        Console.WriteLine($"Exception   : {ex.GetType().Name}");
        Console.WriteLine($"Message     : {ex.Message}");
    }

    private static void DisplayHistory()
    {
        Console.WriteLine("\n========== REQUEST HISTORY ==========");
        IReadOnlyList<RequestHistoryItem> items = service.GetHistory();

        if (items.Count == 0)
        {
            Console.WriteLine("No requests have been processed.");
            return;
        }

        foreach (RequestHistoryItem item in items)
        {
            Console.WriteLine($"{item.Timestamp:HH:mm:ss} | {item.StatusCode} {item.StatusName} | {item.Category} | {item.RequestUrl}");
        }
    }

    private static void DisplayStatistics()
    {
        var stats = service.GetResponseStatistics();

        Console.WriteLine("\n========== RESPONSE STATISTICS ==========");
        Console.WriteLine($"Total Requests          : {stats.TotalRequests}");
        Console.WriteLine($"Successful Responses    : {stats.SuccessfulResponses}");
        Console.WriteLine($"Redirection Responses   : {stats.RedirectionResponses}");
        Console.WriteLine($"Client-Side Errors      : {stats.ClientSideErrors}");
        Console.WriteLine($"Server-Side Errors      : {stats.ServerSideErrors}");
    }
}
