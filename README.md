# Logging with Serilog

A small .NET 8 API for studying structured logging with Serilog and its sinks.

## Sinks

`LoggerConfiguration` defines three destinations:

| Sink | Destination |
|---|---|
| Console | Terminal output |
| File | `log.txt`, with one file per day |
| Seq | `http://localhost:5341` |

This configuration is not connected to the application startup yet, so the test endpoint still writes through the
default .NET logger.

## Running locally

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project LoggingApi --launch-profile http
```

Swagger opens at `http://localhost:5255/swagger`. `POST /api/Test/test-logger` writes one information, one warning
and one error message.
