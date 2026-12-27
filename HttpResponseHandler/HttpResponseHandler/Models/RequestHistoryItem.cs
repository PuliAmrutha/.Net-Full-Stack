namespace HttpResponseHandler.Models;

public record RequestHistoryItem(
    string RequestUrl,
    int StatusCode,
    string StatusName,
    string Category,
    string Message,
    DateTime Timestamp
);
