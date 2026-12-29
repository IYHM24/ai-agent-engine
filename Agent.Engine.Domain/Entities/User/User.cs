using Agent.Engine.Domain.Enums.Roles;
using Agent.Engine.Domain.ValueObjects.Email;
using Agent.Engine.Domain.ValueObjects.Ids;

namespace Agent.Engine.Domain.Entities;

public sealed record User
{
    public UserId Id { get; private set; } = null!;
    public UserEmail Email { get; private set; } = null!;
    public string FullName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime LastUpdatedUtc { get; private set; }

    private User() { }

    #region Metodo de creación de usuario

    /// <summary>
    /// Crear Usuario - Dominio
    /// </summary>
    /// <param name="email"></param>
    /// <param name="fullName"></param>
    /// <param name="passwordHash"></param>
    /// <param name="role"></param>
    /// <returns></returns>
    public static User Create(
         string email,
         string fullName,
         string passwordHash,
         UserRole role = UserRole.User)
    {
        return new User
        {
            Id = UserId.New(),
            Email = UserEmail.Create(email),
            FullName = fullName.Trim(),
            PasswordHash = passwordHash,
            Role = role,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            LastUpdatedUtc = DateTime.UtcNow,
        };
    }

    #endregion

    #region Metodos de actualización de propiedades del usuario

    /// <summary>
    /// Actualizar el nombre completo del usuario - Dominio
    /// </summary>
    /// <param name="fullName"></param>
    /// <param name="email"></param>
    public void UpdateFullName(
        string fullName
    )
    {
        FullName = fullName.Trim();
        LastUpdatedUtc = DateTime.UtcNow;
    }

    /// <summary>
    /// Actualizar el Rol del usuario - Dominio
    /// </summary>
    /// <param name="role"></param>
    public void UpdateUserRole(UserRole role)
    {
        Role = role;
        LastUpdatedUtc = DateTime.UtcNow;
    }

    /// <summary>
    /// Actualizar la contraseña - Dominio
    /// </summary>
    /// <param name="newPasswordHash"></param>
    public void UpdatePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        LastUpdatedUtc = DateTime.UtcNow;
    }

    /// <summary>
    /// Actualizar el correo electronico
    /// </summary>
    /// <param name="newEmail"></param>
    public void UpdateEmail(string newEmail)
    {
        Email = UserEmail.Create(newEmail);
        LastUpdatedUtc = DateTime.UtcNow;
    }

    #endregion

    #region Metodos de estado del usuario

    /// <summary>
    /// Deshabilitar/ habilitar usuario - Dominio
    /// </summary>
    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;

    #endregion

}