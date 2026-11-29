using AmirFix.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace AmirFix.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                _logger.LogError(
                    exception,
                    "An exception occurred after the response started. TraceId: {TraceId}",
                    context.TraceIdentifier);

                throw;
            }

            var (statusCode, title, detail) = MapException(exception);

            if (statusCode >= 500)
            {
                _logger.LogError(
                    exception,
                    "An unhandled exception occurred. TraceId: {TraceId}",
                    context.TraceIdentifier);
            }
            else
            {
                _logger.LogWarning(
                    "Request failed with status {StatusCode}. Exception: {ExceptionType}. TraceId: {TraceId}",
                    statusCode,
                    exception.GetType().Name,
                    context.TraceIdentifier);
            }

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            problem.Extensions["traceId"] = context.TraceIdentifier;

            await context.Response.WriteAsJsonAsync(
                problem,
                cancellationToken: context.RequestAborted);
        }
    }

    private static (int StatusCode, string Title, string Detail)
        MapException(Exception exception)
    {
        return exception switch
        {
            WarehouseNotFoundException =>
                (
                    StatusCodes.Status404NotFound,
                    "Warehouse Not Found",
                    "The requested warehouse was not found."
                ),

            ProductNotFoundException =>
                (
                    StatusCodes.Status404NotFound,
                    "Product Not Found",
                    "The requested product was not found."
                ),

            KeyNotFoundException =>
                (
                    StatusCodes.Status404NotFound,
                    "Resource Not Found",
                    "The requested resource was not found."
                ),

            InsufficientStockException =>
                (
                    StatusCodes.Status409Conflict,
                    "Insufficient Stock",
                    "There is not enough stock to complete this operation."
                ),

            ConcurrencyConflictException =>
                (
                    StatusCodes.Status409Conflict,
                    "Concurrency Conflict",
                    "The data was modified by another operation. Refresh and try again."
                ),

            DuplicateStockException =>
                (
                    StatusCodes.Status409Conflict,
                    "Duplicate Stock",
                    "Stock already exists for this warehouse and product."
                ),

            ArgumentException =>
                (
                    StatusCodes.Status400BadRequest,
                    "Invalid Request",
                    "One or more supplied values are invalid."
                ),

            _ =>
                (
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    "An unexpected error occurred."
                )
        };
    }
}