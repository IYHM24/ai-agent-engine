namespace Agent.Engine.Api.DTOs.Auth;

/// <summary>
/// DTO para el login en plataforma
/// </summary>
/// <param name="Email"></param>
/// <param name="Password"></param>
public sealed record LoginRequest(
    string Email,
    string Password
);  
