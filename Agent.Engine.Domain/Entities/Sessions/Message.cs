// Agent.Engine.Domain/Entities/Sessions/Message.cs
using Agent.Engine.Domain.Enums.Roles;
using Agent.Engine.Domain.Enums;
using Agent.Engine.Domain.Exceptions;
using Agent.Engine.Domain.ValueObjects.Ids;

namespace Agent.Engine.Domain.Entities.Sessions;

/// <summary>
/// Entidad Mensaje
/// </summary>
public sealed class Message
{
    //
    // Propiedades
    //
    public MessageId Id { get; }
    public MessageRole Role { get; }
    public string Content { get; }
    public MessageStatus Status { get; }
    public DateTimeOffset CreatedAt { get; }

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="id"></param>
    /// <param name="role"></param>
    /// <param name="content"></param>
    /// <param name="status"></param>
    /// <param name="createdAt"></param>
    private Message(
        MessageId id,
        MessageRole role,
        string content,
        MessageStatus status,
        DateTimeOffset createdAt)
    {
        Id = id;
        Role = role;
        Content = content;
        Status = status;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Crear mensaje para el usuario
    /// </summary>
    /// <param name="content"></param>
    /// <param name="createdAt"></param>
    /// <returns></returns>
    /// <exception cref="DomainException"></exception>
    internal static Message CreateUser(string content, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("El mensaje no puede estar vacío.");

        return new Message(
            MessageId.New(),
            MessageRole.User,
            content.Trim(),
            MessageStatus.Completed,
            createdAt);
    }

    /// <summary>
    /// Crear el mensaje para el asistente
    /// </summary>
    /// <param name="content"></param>
    /// <param name="status"></param>
    /// <param name="createdAt"></param>
    /// <returns></returns>
    /// <exception cref="DomainException"></exception>
    internal static Message CreateAssistant(
        string content,
        MessageStatus status,
        DateTimeOffset createdAt)
    {
        if (status == MessageStatus.Completed && string.IsNullOrWhiteSpace(content))
            throw new DomainException("La respuesta completada no puede estar vacía.");

        return new Message(
            MessageId.New(),
            MessageRole.Assistant,
            content,
            status,
            createdAt);
    }
}