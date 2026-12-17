// Agent.Engine.Application/UseCases/Chat/SendMessage/ChatStreamModels.cs
namespace Agent.Engine.Application.UseCases.Chat.SendMessage;

public sealed record ChatStreamCommand(
    Guid? SessionId,
    string Message,
    DateTimeOffset RequestedAt);

// Type: "session" | "delta" | "done"
public sealed record ChatStreamEvent(
    string Type,
    Guid? SessionId = null,
    string? Delta = null);