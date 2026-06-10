namespace RevenueRecognition.Api.Services;

public class BusinessException(string message, int statusCode = StatusCodes.Status400BadRequest) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}