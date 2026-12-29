using System;
using System.Collections.Generic;
using System.Text;

namespace Agent.Engine.Application.Ports;

/// <summary>
/// Interfaz del encriptador de contraseñas
/// </summary>
public interface IPasswordHasher
{

    /// <summary>
    /// Hashea la contraseña proporcionada
    /// </summary>
    /// <param name="password">La contraseña a hashear</param>
    /// <returns>El hash de la contraseña</returns>
    string Hash(string password); 
    
    /// <summary>
    /// Verifica si la contraseña proporcionada coincide con el hash
    /// </summary>
    /// <param name="password">La contraseña a verificar</param>
    /// <param name="passwordHash">El hash de la contraseña</param>
    /// <returns>True si la contraseña coincide con el hash, de lo contrario False</returns>
    bool Verify(string password, string passwordHash);
}
