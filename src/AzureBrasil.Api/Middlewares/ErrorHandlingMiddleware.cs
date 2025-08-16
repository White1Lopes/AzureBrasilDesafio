using System.Text.Json;
using AzureBrasil.Api.Responses;

namespace AzureBrasil.Api.Middlewares;

public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);

            switch (context.Response.StatusCode)
            {
                case 401:
                    await HandleUnauthorizedAsync(context);
                    break;
                case >= 400:
                    await HandleErrorResponseAsync(context);
                    break;
            }
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleUnauthorizedAsync(HttpContext context)
    {
        var response = new Response<object>(null, "Acesso não autorizado", 401, false);
        await WriteResponseAsync(context, response, 401);
    }

    private async Task HandleErrorResponseAsync(HttpContext context)
    {
        var statusCode = context.Response.StatusCode;
        var message = statusCode switch
        {
            404 => "Recurso não encontrado",
            403 => "Acesso negado",
            _ => "Erro no servidor"
        };

        var response = new Response<object>(null, message, statusCode, false);
        await WriteResponseAsync(context, response, statusCode);
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        logger.LogError(ex, "Erro não tratado");
        
        var response = new Response<object>(null, "Erro interno do servidor", 500, false);
        await WriteResponseAsync(context, response, 500);
    }

    private static async Task WriteResponseAsync<T>(HttpContext context, Response<T> response, int statusCode)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        await context.Response.WriteAsync(json);
    }
}