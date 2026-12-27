# HttpResponseHandler

A .NET 10 C# Console Application that simulates HTTP responses and demonstrates custom exception handling.

## Run

1. Extract the ZIP file.
2. Open a terminal in the `HttpResponseHandler` folder.
3. Run:

```bash
dotnet restore
dotnet run
```

## Notes

- No external API, database, or ASP.NET Core is used.
- Status codes are simulated locally.
- 304 Not Modified returns a cached-response simulation and does not throw a redirection exception.
- 307 and 308 redirect exception messages explain that the original HTTP method is preserved.
- Request history and response statistics are maintained while the application is running.
- The custom 501 exception is named `NotImplementedException` inside the project's ServerErrors namespace to match the assignment. It is distinct from `System.NotImplementedException`.
