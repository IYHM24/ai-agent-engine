// Agent.Engine.Domain/Entities/Sessions/UserSession.cs
using Agent.Engine.Domain.Exceptions;
using Agent.Engine.Domain.Enums;
using Agent.Engine.Domain.ValueObjects.Ids;

namespace Agent.Engine.Domain.Entities.Sessions;

public sealed class UserSession
{
    ///
    /// Propiedades - Mensajes
    ///
    private readonly List<Message> _messages = [];

    ///
    /// Propiedades
    ///
    public SessionId Id { get; }
    public int MaxMessages { get; }
    public bool IsClosed { get; private set; }
    public DateTimeOffset CreatedAt { get; }
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="id"></param>
    /// <param name="maxMessages"></param>
    /// <param name="createdAt"></param>
    private UserSession(SessionId id, int maxMessages, DateTimeOffset createdAt)
    {
        Id = id;
        MaxMessages = maxMessages;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Iniciar una nueva sesion de usuario
    /// </summary>
    /// <param name="maxMessages"></param>
    /// <param name="createdAt"></param>
    /// <returns></returns>
    /// <exception cref="DomainException"></exception>
    public static UserSession Start(int maxMessages, DateTimeOffset createdAt)
    {
        //if (maxMessages <= 0)
        //    throw new DomainException("El límite de mensajes debe ser mayor a cero.");
        
        return new UserSession(SessionId.New(), maxMessages, createdAt);
    }

    /// <summary>
    /// Agregar mensaje del usuario a la sesion
    /// </summary>
    /// <param name="content"></param>
    /// <param name="sentAt"></param>
    /// <returns></returns>
    /// <exception cref="DomainException"></exception>
    public Message AddUserMessage(string content, DateTimeOffset sentAt)
    {
        EnsureOpen();

        if (MaxMessages > 0 && _messages.Count >= MaxMessages)
            throw new DomainException($"La sesión alcanzó el límite de {MaxMessages} mensajes.");

        var message = Message.CreateUser(content, sentAt);
        _messages.Add(message);
        return message;
    }

    /// <summary>
    /// Generar y agregar mensaje del agente IA a la sesion
    /// </summary>
    /// <param name="content"></param>
    /// <param name="status"></param>
    /// <param name="createdAt"></param>
    /// <returns></returns>
    public Message RecordAssistantMessage(
        string content,
        MessageStatus status,
        DateTimeOffset createdAt)
    {
        EnsureOpen();

        var message = Message.CreateAssistant(content, status, createdAt);
        _messages.Add(message);
        return message;
    }

    /// <summary>
    /// Obtener el historial
    /// </summary>
    /// <returns></returns>
    public IReadOnlyList<Message> GetHistorySnapshot() =>
        _messages
            .Where(m => !string.IsNullOrWhiteSpace(m.Content))
            .ToList();

    /// <summary>
    /// Cerrar sesion del usuario
    /// </summary>
    public void Close() => IsClosed = true;

    /// <summary>
    /// Verificar si esta abierta la sesion del usuario
    /// </summary>
    /// <exception cref="DomainException"></exception>
    private void EnsureOpen()
    {
        if (IsClosed)
            throw new DomainException("La sesión está cerrada.");
    }
}