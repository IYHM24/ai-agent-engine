using Agent.Engine.Application.UseCases.Users.Handlers;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using RegisterRequest =  Agent.Engine.Api.DTOs.Auth.RegisterRequest;
using LoginRequest =  Agent.Engine.Api.DTOs.Auth.LoginRequest;

namespace Agent.Engine.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly UserHandlers _userHandlers;

    public AuthController(
        UserHandlers userHandlers
    )
    {
        _userHandlers = userHandlers;
    }

    /// <summary>
    /// Registrar un Usuario
    /// </summary>
    /// <param name="request">Datos del usuario a registrar</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Resultado de la operación</returns>
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken ct)
    {
        var command = new RegisterUserCommand(
            request.Email,
            request.FullName,
            request.Password);

        var userId = await _userHandlers.HandleRegisterAsync(command, ct);

        return Created(string.Empty, new { Id = userId });
    }

    /// <summary>
    /// Iniciar sesión y obtener Bearer Token JWT
    /// </summary>
    /// <param name="request">Credenciales del usuario</param>
    /// <param name="ct">Token de cancelación</param>
    /// <returns>Token JWT de acceso</returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken ct)
    {
        var command = new LoginUserCommand(
            request.Email,
            request.Password);

        var token = await _userHandlers.HandleLoginAsync(command, ct);

        return Ok(new { Token = token });
    }

}