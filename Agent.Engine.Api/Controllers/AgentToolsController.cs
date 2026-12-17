using Agent.Engine.Api.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Text.Json;

namespace Agent.Engine.Api.Controllers;

[ApiController]
[Route("agent")]
public class AgentToolController : ControllerBase
{
    private readonly Kernel _kernel;

    // Inyección de dependencias del Kernel configurado en Program.cs
    public AgentToolController(Kernel kernel)
    {
        _kernel = kernel;
    }

    /// <summary>
    /// Endpoint para comprobar la conectividad del agente y su tiempo de respuesta.
    /// </summary>
    [HttpGet("ping")]
    public async Task<IActionResult> Ping(CancellationToken cancellationToken)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            var chatService = _kernel.GetRequiredService<IChatCompletionService>();

            var history = new ChatHistory();
            history.AddUserMessage("ping");

            // Solicitamos una respuesta mínima para comprobar que el modelo (Ollama) responda
            var response = await chatService.GetChatMessageContentAsync(
                history,
                cancellationToken: cancellationToken
            );

            stopwatch.Stop();

            return Ok(new
            {
                status = "online",
                agent = "Devenir AI Agent",
                latencyMs = stopwatch.ElapsedMilliseconds,
                timestamp = DateTime.UtcNow,
                modelResponse = response.Content?.Trim() ?? "pong"
            });
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                status = "offline",
                agent = "Devenir AI Agent",
                latencyMs = stopwatch.ElapsedMilliseconds,
                timestamp = DateTime.UtcNow,
                error = ex.Message
            });
        }
    }

    /// <summary>
    /// Opción 1: Consulta directa con Prompt
    /// </summary>
    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return BadRequest("El prompt no puede estar vacío.");
        }

        // Ejecuta el prompt contra el modelo configurado en el Kernel (Ollama)
        var result = await _kernel.InvokePromptAsync(request.Prompt);

        return Ok(new AskResponse { Response = result.ToString() });
    }
    
}

