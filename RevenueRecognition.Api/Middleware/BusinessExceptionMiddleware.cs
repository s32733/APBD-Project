using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using RevenueRecognition.Api.Models;
using RevenueRecognition.Api.Services;

namespace RevenueRecognition.Api.Middleware;

public class BusinessExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (BusinessException ex)
        {
            context.Response.StatusCode = ex.StatusCode;
            await context.Response.WriteAsJsonAsync(new ErrorDto(ex.Message));
        }
    }
}