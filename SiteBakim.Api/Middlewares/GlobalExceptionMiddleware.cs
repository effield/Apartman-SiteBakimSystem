using System.Diagnostics;
using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace SiteBakim.Api.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (BusinessRuleException ex)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            _logger.LogWarning("İş kuralı ihlali! TraceId: {TraceId}, Mesaj: {Message}", traceId, ex.Message);

            await WriteProblemAsync(
                context,
                HttpStatusCode.BadRequest,
                "İş kuralı ihlali.",
                ex.Message,
                traceId);
        }
        catch (Exception ex)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            _logger.LogError(ex, "Beklenmeyen sistem hatası! TraceId: {TraceId}, Mesaj: {Message}", traceId, ex.Message);

            await WriteProblemAsync(
                context,
                HttpStatusCode.InternalServerError,
                "Sunucu tarafında beklenmeyen bir hata oluştu.",
                "İşleminiz şu anda gerçekleştirilemiyor. Lütfen daha sonra tekrar deneyin.",
                traceId);
        }
    }

    private static async Task WriteProblemAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string title,
        string detail,
        string traceId)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var problem = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };
        problem.Extensions["traceId"] = traceId;

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, jsonOptions));
    }
}
