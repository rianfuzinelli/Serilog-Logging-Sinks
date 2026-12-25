# Logging with Serilog

A small .NET 8 API for studying structured logging with Serilog and its sinks.

## Sinks

Everything written through the standard `ILogger` goes to three destinations:

| Sink | Destination |
|---|---|
| Console | Terminal output |
| File | `log.txt`, with one file per day |
| Seq | `http://localhost:5341` |

Seq is optional. Without it, the console and file sinks work as usual.

## Running locally

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project LoggingApi --launch-profile http
```

Swagger opens at `http://localhost:5255/swagger`. `POST /api/Test/test-logger` writes one information, one warning
and one error message.
