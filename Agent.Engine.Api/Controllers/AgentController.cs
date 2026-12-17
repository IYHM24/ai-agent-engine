using Agent.Engine.Api.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Text.Json;

namespace Agent.Engine.Api.Controllers;

[ApiController]
[Route("agent")]
public class AgentController : ControllerBase
{
    private readonly Kernel _kernel;

    // Inyección de dependencias del Kernel configurado en Program.cs
    public AgentController(Kernel kernel)
    {
        _kernel = kernel;
    }

    /// <summary>
    /// Opción 2: Uso del servicio de Chat con rol de sistema
    /// </summary>
    [HttpPost("chat/basic")]
    public async Task<IActionResult> Chat([FromBody] AskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return BadRequest("El prompt no puede estar vacío.");
        }

        var chatCompletionService = _kernel.GetRequiredService<IChatCompletionService>();

        var history = new ChatHistory();
        history.AddSystemMessage("Eres un asistente técnico útil y conciso.");
        history.AddUserMessage(request.Prompt);

        var result = await chatCompletionService.GetChatMessageContentAsync(history);

        return Ok(new AskResponse { Response = result.Content ?? string.Empty });
    }

    /// <summary>
    /// Endpoint STREAMING (Texto plano puro sin formato JSON)
    /// </summary>
    [HttpPost("chat/stream/text-palin")]
    public async Task StreamChat(
        [FromBody] StreamAskRequest request,
        CancellationToken cancellationToken

    )
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return;
        }

        // Definimos la respuesta como texto plano en UTF-8
        Response.ContentType = "text/plain; charset=utf-8";

        var chatService = _kernel.GetRequiredService<IChatCompletionService>();
        var history = new ChatHistory();

        var systemPrompt = !string.IsNullOrWhiteSpace(request.SystemPrompt)
            ? request.SystemPrompt
            : "Eres un asistente de IA carismático, técnico pero muy cercano, con un toque de humor, respuestas claras y sin rodeos corporativos aburridos.";

        history.AddSystemMessage(systemPrompt);
        history.AddUserMessage(request.Prompt);

        var streamingResponse = chatService.GetStreamingChatMessageContentsAsync(
            chatHistory: history,
            cancellationToken: cancellationToken
        );

        // Escribimos los tokens directamente en el HTTP Body sin pasar por el serializador JSON
        await foreach (var chunk in streamingResponse)
        {
            if (!string.IsNullOrEmpty(chunk.Content))
            {
                await Response.WriteAsync(chunk.Content, cancellationToken);
                //await Response.Body.FlushAsync(cancellationToken); // Forzar el envío inmediato
            }
        }
    }

    [HttpPost("chat")]
    public async Task StreamChat([FromBody] ChatRequestStreamDto request, CancellationToken cancellationToken)
    {
        // 1. Cabeceras obligatorias para el protocolo de Vercel AI SDK
        Response.ContentType = "text/event-stream; charset=utf-8";
        Response.Headers.Append("x-vercel-ai-ui-message-stream", "v1");

        var chatCompletion = _kernel.GetRequiredService<IChatCompletionService>();
        var history = new ChatHistory();


        // 💡 AGREGAR EL SYSTEM PROMPT DE INSTRUCCIÓN AQUÍ AL INICIO
        string systemInstruction = @"Responde las inquietudes del usuario";

        history.AddSystemMessage(systemInstruction);

        foreach (var msg in request.Messages)
        {
            var text = msg.GetText();
            if (string.IsNullOrWhiteSpace(text)) continue;

            if (msg.Role.Equals("user", StringComparison.OrdinalIgnoreCase))
                history.AddUserMessage(text);
            else if (msg.Role.Equals("assistant", StringComparison.OrdinalIgnoreCase))
                history.AddAssistantMessage(text);
        }

        var stream = chatCompletion.GetStreamingChatMessageContentsAsync(history, cancellationToken: cancellationToken);

        // Identificador único para el bloque de texto
        string messageId = Guid.NewGuid().ToString();

        // 2. Enviar el evento de inicio (text-start)
        await Response.WriteAsync($"data: {{\"type\":\"text-start\",\"id\":\"{messageId}\"}}\n\n", cancellationToken);
        await Response.Body.FlushAsync(cancellationToken);

        try
        {
            await foreach (var chunk in stream)
            {
                if (!string.IsNullOrEmpty(chunk.Content))
                {
                    // JsonSerializer.Serialize escapa correctamente las comillas y saltos de línea del chunk
                    var escapedDelta = JsonSerializer.Serialize(chunk.Content);

                    // 3. Enviar cada fragmento como text-delta
                    await Response.WriteAsync($"data: {{\"type\":\"text-delta\",\"id\":\"{messageId}\",\"delta\":{escapedDelta}}}\n\n", cancellationToken);
                    await Response.Body.FlushAsync(cancellationToken);
                }
            }

            // 4. Enviar el cierre del mensaje (text-end) y terminar el stream ([DONE])
            await Response.WriteAsync($"data: {{\"type\":\"text-end\",\"id\":\"{messageId}\"}}\n\n", cancellationToken);
            await Response.WriteAsync("data: [DONE]\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }
        catch (Exception)
        {
        }
        finally
        {

        }

    }


}

