using System;
using System.Collections.Generic;
using System.Text;

namespace Agent.Engine.Domain.ValueObjects.Email;

public sealed record UserEmail(string Value)
{
    public static UserEmail Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));
        // Basic email format validation
        if (!email.Contains("@") || !email.Contains("."))
            throw new ArgumentException("Invalid email format.", nameof(email));
        return new UserEmail(email.Trim().ToLowerInvariant());
    }
}