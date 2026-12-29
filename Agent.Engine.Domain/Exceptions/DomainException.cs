// Agent.Engine.Domain/Exceptions/DomainException.cs
namespace Agent.Engine.Domain.Exceptions;

/// <summary>
/// Excepciones a nivel de capa de dominio
/// </summary>
/// <param name="message"></param>
public class DomainException(string message) : Exception(message);