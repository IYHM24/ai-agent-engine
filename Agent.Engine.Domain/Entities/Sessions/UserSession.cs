// Agent.Engine.Domain/Entities/Sessions/UserSession.cs
using Agent.Engine.Domain.Exceptions;
using Agent.Engine.Domain.Enums;
using Agent.Engine.Domain.ValueObjects.Ids;

namespace Agent.Engine.Domain.Entities.Sessions;

public sealed class UserSession
{
    private readonly List<Message> _messages = [];

    public SessionId Id { get; }
    public int MaxMessages { get; }
    public bool IsClosed { get; private set; }
    public DateTimeOffset CreatedAt { get; }
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

    private UserSession(SessionId id, int maxMessages, DateTimeOffset createdAt)
    {
        Id = id;
        MaxMessages = maxMessages;
        CreatedAt = createdAt;
    }

    public static UserSession Start(int maxMessages, DateTimeOffset createdAt)
    {
        if (maxMessages <= 0)
            throw new DomainException("El límite de mensajes debe ser mayor a cero.");

        return new UserSession(SessionId.New(), maxMessages, createdAt);
    }

    public Message AddUserMessage(string content, DateTimeOffset sentAt)
    {
        EnsureOpen();

        if (_messages.Count >= MaxMessages)
            throw new DomainException($"La sesión alcanzó el límite de {MaxMessages} mensajes.");

        var message = Message.CreateUser(content, sentAt);
        _messages.Add(message);
        return message;
    }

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

    public IReadOnlyList<Message> GetHistorySnapshot() =>
        _messages
            .Where(m => !string.IsNullOrWhiteSpace(m.Content))
            .ToList();

    public void Close() => IsClosed = true;

    private void EnsureOpen()
    {
        if (IsClosed)
            throw new DomainException("La sesión está cerrada.");
    }
}