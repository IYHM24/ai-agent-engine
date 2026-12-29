using System;
using System.Collections.Generic;
using System.Text;

namespace Agent.Engine.Infrastructure.Extensions.Options;

/// <summary>
/// Opciones para la configuracion del agente
/// </summary>
public sealed record AgentAiOptions
{
    // Debe ser EXACTAMENTE igual al nombre de la llave en appsettings.json
    public const string SectionName = "AgentConfig";

    public required string Endpoint { get; init; }
    public required string ModelId { get; init; }

}

