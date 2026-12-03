using EcoCycle.Api.Services;
using EcoCycle.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EcoCycle.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(ITokenService tokenService) : ControllerBase
{
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("token")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public ActionResult<TokenResponse> CreateToken([FromBody] LoginRequest request)
    {
        var token = tokenService.CreateToken(request.Username, request.Password);
        return token is null
            ? Unauthorized(new ProblemDetails { Status = StatusCodes.Status401Unauthorized, Title = "Credenciais inválidas." })
            : Ok(token);
    }
}
