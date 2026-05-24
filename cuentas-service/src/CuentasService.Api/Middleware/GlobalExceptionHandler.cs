using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using CuentasService.Domain.Exceptions;

namespace CuentasService.Api.Middleware;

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
        catch (SaldoNoDisponibleException ex)
        {
            await HandleExceptionAsync(context, HttpStatusCode.Conflict, ex.Message, "Saldo insuficiente");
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
            await HandleExceptionAsync(context, HttpStatusCode.Conflict, "El registro ya existe (duplicado)", "Duplicate entry");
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
