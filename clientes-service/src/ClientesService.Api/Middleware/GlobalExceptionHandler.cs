using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ClientesService.Domain.Exceptions;

namespace ClientesService.Api.Middleware;

public class GlobalExceptionHandler
{
    private readonly RequestDelegate _next;

    public GlobalExceptionHandler(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            var msg = string.Join("; ", ex.Errors.Select(e => e.ErrorMessage));
            await HandleExceptionAsync(context, HttpStatusCode.BadRequest, msg, "Validation error");
        }
        catch (DomainException ex)
        {
            await HandleExceptionAsync(context, HttpStatusCode.BadRequest, ex.Message, "Domain validation error");
        }
        catch (KeyNotFoundException ex)
        {
            await HandleExceptionAsync(context, HttpStatusCode.NotFound, ex.Message, "Resource not found");
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("unique", StringComparison.OrdinalIgnoreCase) == true || ex.InnerException?.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) == true)
        {
            await HandleExceptionAsync(context, HttpStatusCode.Conflict, "El registro ya existe (identificación duplicada)", "Duplicate entry");
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, HttpStatusCode.InternalServerError, ex.Message, "Internal server error");
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, HttpStatusCode statusCode, string message, string error)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            timestamp = DateTime.UtcNow.ToString("o"),
            status = (int)statusCode,
            error,
            message,
            path = context.Request.Path.Value
        };

        var json = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
    }
}
