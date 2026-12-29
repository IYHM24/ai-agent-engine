// Agent.Engine.Infrastructure/AI/SemanticKernelAgentStreamer.cs
using System.Runtime.CompilerServices;
using Agent.Engine.Application.Ports;
using Agent.Engine.Domain.Entities.Sessions;
using Agent.Engine.Domain.Enums.Roles;
using Microsoft.SemanticKernel.ChatCompletion;

namespace Agent.Engine.Infrastructure.AI;

public sealed class SemanticKernelAgentStreamer(IChatCompletionService chatCompletion)
    : IAgentStreamer
{
    public async IAsyncEnumerable<string> StreamAnswerAsync(
        string message,
        IReadOnlyCollection<Message> history,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var chatHistory = new ChatHistory();
        chatHistory.AddSystemMessage("Eres un asistente útil, claro y conciso.");

        foreach (var msg in history)
        {
            if (msg.Role == MessageRole.User)
                chatHistory.AddUserMessage(msg.Content);
            else
                chatHistory.AddAssistantMessage(msg.Content);
        }

        chatHistory.AddUserMessage(message);

        await foreach (var update in chatCompletion.GetStreamingChatMessageContentsAsync(
                           chatHistory,
                           cancellationToken: ct))
        {
            if (!string.IsNullOrEmpty(update.Content))
                yield return update.Content;
        }
    }
}