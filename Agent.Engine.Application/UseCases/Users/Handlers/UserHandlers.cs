// Agent.Engine.Application/UseCases/Users/Register/RegisterUserHandler.cs
using Agent.Engine.Application.Ports; // Donde definas IPasswordHasher
using Agent.Engine.Domain.Entities;
using Agent.Engine.Domain.Exceptions;
using Agent.Engine.Domain.Repositories;
using Agent.Engine.Domain.ValueObjects.Email;

namespace Agent.Engine.Application.UseCases.Users.Handlers;

public sealed class UserHandlers
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenFactory _jwtTokenGenerator;

    public UserHandlers(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenFactory jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    /// <summary>
    /// Registrar un nuevo usuario
    /// </summary>
    /// <param name="command"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public async Task<Guid> HandleRegisterAsync(RegisterUserCommand command, CancellationToken ct = default)
    {
        var email = UserEmail.Create(command.Email);

        if (await _userRepository.ExistsByEmailAsync(email, ct))
            throw new InvalidOperationException("El correo ya está registrado.");

        var passwordHash = _passwordHasher.Hash(command.Password);

        var user = User.Create(command.Email, command.FullName, passwordHash);

        await _userRepository.AddAsync(user, ct);
        await _userRepository.SaveChangesAsync(ct);

        return user.Id.Value;
    }

    /// <summary>
    /// Realizar el login de un usuario en la plataforma
    /// </summary>
    public async Task<string> HandleLoginAsync(LoginUserCommand command, CancellationToken ct = default)
    {
        // Obtener el usuario por Email
        var email = UserEmail.Create(command.Email);
        User? user = await _userRepository.GetByEmailAsync(email, ct);

        // Si el usuario no existe, lanzar excepción
        if (user is null)
            throw new DomainException("Credenciales Incorrectas");

        // Validar si el usuario está activo
        if (!user.IsActive)
            throw new DomainException("Usuario Inactivo");

        // Validar clave Hash
        bool isPasswordValid = _passwordHasher.Verify(command.Password, user.PasswordHash);
        if (!isPasswordValid)
            throw new DomainException("Credenciales Incorrectas");

        // 3. Retornar el Bearer Token JWT
        return _jwtTokenGenerator.GenerateToken(user);
    }
}