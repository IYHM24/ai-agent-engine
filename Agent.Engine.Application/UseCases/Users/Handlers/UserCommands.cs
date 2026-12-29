using System;
using System.Collections.Generic;
using System.Text;

namespace Agent.Engine.Application.UseCases.Users.Handlers;

/// <summary>
/// Objeto Dto para registrar
/// </summary>
/// <param name="Email"></param>
/// <param name="FullName"></param>
/// <param name="Password"></param>
public sealed record RegisterUserCommand(
    string Email,
    string FullName,
    string Password);


/// <summary>
/// Objeto Dto para Ingresar
/// </summary>
/// <param name="Email"></param>
/// <param name="Password"></param>
public sealed record LoginUserCommand(
    string Email,
    string Password
);
