// Agent.Engine.Domain/Exceptions/DomainException.cs
namespace Agent.Engine.Domain.Exceptions;

public class DomainException(string message) : Exception(message);