// Agent.Engine.Application/UseCases/Chat/SendMessage/ChatStreamHandler.cs
using System.Runtime.CompilerServices;
using System.Text;
using Agent.Engine.Application.Options;
using Agent.Engine.Application.Ports;
using Agent.Engine.Domain.Entities.Sessions;
using Agent.Engine.Domain.Enums;
using Agent.Engine.Domain.Exceptions;
using Agent.Engine.Domain.Repositories;
using Agent.Engine.Domain.ValueObjects.Ids;
using Microsoft.Extensions.Options;

namespace Agent.Engine.Application.UseCases.Chat.SendMessage;

/// <summary>
/// Manejador de flujo de chat
/// </summary>
public sealed class ChatStreamHandler(
    IOptions<AgentChatOptions> options,
    IUserSessionRepository sessionRepository,
    IAgentStreamer agentStreamer)
{
    /// <summary>
    /// Manejador del flujo de chat tipo Streaming
    /// </summary>
    /// <param name="command"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    /// <exception cref="DomainException"></exception>
    public async IAsyncEnumerable<ChatStreamEvent> HandleAsync(
        ChatStreamCommand command,
        [EnumeratorCancellation] CancellationToken ct = default
    )
    {
        var maxMessages = options.Value.MaxMessages ?? 0;

        var session = command.SessionId is { } id && id != Guid.Empty
            ? await sessionRepository.GetByIdAsync(new SessionId(id), ct)
              ?? throw new DomainException("La sesión no existe.")
            : UserSession.Start(maxMessages: maxMessages, createdAt: command.RequestedAt);

        var history = session.GetHistorySnapshot();
        session.AddUserMessage(command.Message, command.RequestedAt);

        yield return new ChatStreamEvent("session", SessionId: session.Id.Value);

        var buffer = new StringBuilder();
        var completed = false;

        try
        {
            await foreach (var token in agentStreamer.StreamAnswerAsync(
                               command.Message,
                               history,
                               ct))
            {
                buffer.Append(token);
                yield return new ChatStreamEvent("delta", Delta: token);
            }

            completed = true;
        }
        finally
        {
            if (completed)
            {
                if (buffer.Length > 0)
                {
                    session.RecordAssistantMessage(
                        buffer.ToString(),
                        MessageStatus.Completed,
                        DateTimeOffset.UtcNow);
                }

                await sessionRepository.SaveAsync(session, ct);
            }
            else if (ct.IsCancellationRequested && buffer.Length > 0)
            {
                session.RecordAssistantMessage(
                    buffer.ToString(),
                    MessageStatus.Cancelled,
                    DateTimeOffset.UtcNow);

                await sessionRepository.SaveAsync(session, CancellationToken.None);
            }
        }

        yield return new ChatStreamEvent("done", SessionId: session.Id.Value);
    }

}