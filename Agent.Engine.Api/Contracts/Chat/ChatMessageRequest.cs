// Agent.Engine.Api/Contracts/Chat/ChatMessageRequest.cs
namespace Agent.Engine.Api.Contracts.Chat;

public sealed record ChatMessageRequest(
    string Message,
    Guid? SessionId = null);