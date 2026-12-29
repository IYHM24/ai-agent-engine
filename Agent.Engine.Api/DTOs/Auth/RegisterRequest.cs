namespace Agent.Engine.Api.DTOs.Auth;

/// <summary>
/// DTO inmutable de registro
/// </summary>
/// <param name="Email"></param>
/// <param name="FullName"></param>
/// <param name="Password"></param>
public sealed record RegisterRequest(
    string Email,
    string FullName,
    string Password
);