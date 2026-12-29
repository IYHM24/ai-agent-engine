// Agent.Engine.Api/Controllers/ChatController.cs
using System.Text.Json;
using Agent.Engine.Api.Contracts.Chat;
using Agent.Engine.Application.UseCases.Chat.SendMessage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agent.Engine.Api.Controllers;

/// <summary>
/// Controlador Chat Agente
/// </summary>
/// <param name="handler"></param>
[Authorize]
[ApiController]
[Route("api/chat")]
public sealed class ChatController(ChatStreamHandler handler) : ControllerBase
{
    /// <summary>
    /// Opciones de configuracion JSON
    /// </summary>
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Endpoint de chat streaming
    /// </summary>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    [HttpPost("stream")]
    public async Task Stream(
        [FromBody] ChatMessageRequest request,
        CancellationToken ct)
    {

        var command = new ChatStreamCommand(
            request.SessionId,
            request.Message,
            DateTimeOffset.UtcNow);

        var headersSent = false;

        try
        {
            await foreach (var evt in handler.HandleAsync(command, ct))
            {
                if (!headersSent)
                {
                    Response.ContentType = "text/event-stream";
                    Response.Headers.CacheControl = "no-cache";
                    Response.Headers["X-Accel-Buffering"] = "no";
                    headersSent = true;
                }

                var payload = JsonSerializer.Serialize(evt, JsonOptions);
                await Response.WriteAsync($"event: {evt.Type}\ndata: {payload}\n\n", ct);
                await Response.Body.FlushAsync(ct);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Cliente cerró la conexión o detuvo la respuesta
        }
    }
}