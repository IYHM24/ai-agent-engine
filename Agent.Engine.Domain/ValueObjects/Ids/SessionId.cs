using System;
using System.Collections.Generic;
using System.Text;

namespace Agent.Engine.Domain.ValueObjects.Ids;

/// <summary>
/// Value Object SessionId
/// </summary>
/// <param name="Value"></param>
public sealed record SessionId(Guid Value)
{
    public static SessionId New() => new(Guid.NewGuid());
}