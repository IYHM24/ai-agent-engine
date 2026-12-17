// Agent.Engine.Api/Contracts/Queries/AskQuestionRequest.cs
namespace Agent.Engine.Api.Contracts.Queries;

public sealed record AskQuestionRequest(
    Guid SessionId,
    string Question,
    int TopK = 5);