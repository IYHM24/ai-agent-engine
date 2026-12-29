using System;
using System.Collections.Generic;
using System.Text;

namespace Agent.Engine.Domain.Enums;

/// <summary>
/// Estados de los mensajes
/// </summary>
public enum MessageStatus
{
    Completed,
    Cancelled,
    Failed
}