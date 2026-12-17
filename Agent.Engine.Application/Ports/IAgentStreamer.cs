// Agent.Engine.Application/Ports/IAgentStreamer.cs
using Agent.Engine.Domain.Entities.Sessions;

namespace Agent.Engine.Application.Ports;

public interface IAgentStreamer
{
    IAsyncEnumerable<string> StreamAnswerAsync(
        string message,
        IReadOnlyCollection<Message> history,
        CancellationToken ct = default);
}