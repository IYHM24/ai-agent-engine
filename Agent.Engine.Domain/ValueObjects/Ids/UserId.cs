using System;
using System.Collections.Generic;
using System.Text;

namespace Agent.Engine.Domain.ValueObjects.Ids;

/// <summary>
/// Value Object UserId
/// </summary>
/// <param name="Value"></param>
public sealed record UserId(Guid Value)
{
    public static UserId New() => new(Guid.NewGuid());
}