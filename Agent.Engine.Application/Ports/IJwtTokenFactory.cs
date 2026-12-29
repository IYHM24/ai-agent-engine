// Agent.Engine.Application/Ports/IAgentStreamer.cs
using Agent.Engine.Domain.Entities;
using Agent.Engine.Domain.Entities.Sessions;

namespace Agent.Engine.Application.Ports;

public interface IJwtTokenFactory
{
    string GenerateToken(User user);
}