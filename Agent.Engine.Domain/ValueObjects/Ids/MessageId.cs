using System;
using System.Collections.Generic;
using System.Text;

namespace Agent.Engine.Domain.ValueObjects.Ids;

public sealed record MessageId(Guid Value)
{
    public static MessageId New() => new(Guid.NewGuid());
}