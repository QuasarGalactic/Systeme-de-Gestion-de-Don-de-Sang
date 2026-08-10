/*
namespace SGDS.Server.API.Middleware;

using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Http; // Assurez-vous d'avoir cet import pour HttpContext

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var message = "Une erreur inattendue est survenue.";

        // Gestion spécifique des erreurs de validation (FluentValidation)
        if (exception is ValidationException validationException)
        {
            code = HttpStatusCode.BadRequest;
            // On renvoie un objet plus structuré pour le client
            message = JsonSerializer.Serialize(validationException.Errors
                .Select(e => new { Field = e.PropertyName, Error = e.ErrorMessage }));
        }
        else if (exception is InvalidOperationException)
        {
            code = HttpStatusCode.Conflict;
            message = exception.Message;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        var result = JsonSerializer.Serialize(new { error = message });
        return context.Response.WriteAsync(result);
    }
}

*/