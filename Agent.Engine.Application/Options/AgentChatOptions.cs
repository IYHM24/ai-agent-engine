namespace Agent.Engine.Application.Options;

public sealed record AgentChatOptions
{
    /// <summary>
    /// Nombre dentro del appsettings
    /// </summary>
    public const string SectionName = "AgentChatConfig";

    /// <summary>
    /// Cantidad maxima de mensajes - null para ilimitado
    /// </summary>
    public int? MaxMessages { get; init; } = null;
}
