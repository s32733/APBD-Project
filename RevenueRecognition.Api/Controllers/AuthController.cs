using Microsoft.AspNetCore.Mvc;
using RevenueRecognition.Api.Models;
using RevenueRecognition.Api.Services;

namespace RevenueRecognition.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        return Ok(await authService.LoginAsync(request));
    }
}