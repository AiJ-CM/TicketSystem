using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json;
using TicketSystem.Application.Common.Exceptions;
using TicketSystem.Application.Common.Models;

namespace TicketSystem.Api.Middlewares;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, TimeProvider timeProvider) : IExceptionHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var requestId = httpContext.TraceIdentifier ?? Guid.NewGuid().ToString("N")[..8];

        if (exception is OperationCanceledException || httpContext.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation(
                "Request {RequestId} was canceled at {Time}",
                requestId,
                timeProvider.GetUtcNow().UtcDateTime);

            if (!httpContext.Response.HasStarted)
                httpContext.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;

            return true;
        }

        logger.LogError(
            exception,
            "Request {RequestId} failed at {Time} with {StatusCode}",
            requestId,
            timeProvider.GetUtcNow().UtcDateTime,
            exception switch
            {
                BusinessException { ErrorCode: nameof(ErrorCodeEnum.AdminAlreadyExists) } => StatusCodes.Status409Conflict,
                BusinessException => StatusCodes.Status400BadRequest,
                ValidationException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            });

        httpContext.Response.ContentType = "application/json";

        var (statusCode, errorCode, userMessage) = exception switch
        {
            BusinessException bizEx => (
                bizEx.ErrorCode == nameof(ErrorCodeEnum.AdminAlreadyExists)
                    ? StatusCodes.Status409Conflict
                    : StatusCodes.Status400BadRequest,
                bizEx.ErrorCode ?? "BusinessError",
                bizEx.Message
            ),
            ValidationException valEx => (
                StatusCodes.Status400BadRequest,
                "ValidationError",
                string.Join("; ", valEx.Errors.Select(e => e.ErrorMessage))
            ),
            _ => (
                StatusCodes.Status500InternalServerError,
                "InternalServerError",
                "服务器内部错误，请稍后重试"
            )
        };

        httpContext.Response.StatusCode = statusCode;

        var response = ApiResult<object>.Fail(statusCode, userMessage, requestId);

        await httpContext.Response.WriteAsync(
            JsonSerializer.Serialize(response, JsonOptions), cancellationToken);

        return true;
    }
}