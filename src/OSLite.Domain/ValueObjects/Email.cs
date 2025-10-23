using System;
using System.Text.RegularExpressions;

namespace OSLite.Domain.ValueObjects
{
    /// <summary>
    /// VO simples para email. Validação básica.
    /// </summary>
    public sealed record Email
    {
        private static readonly Regex SimpleEmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public string Value { get; }

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Email cannot be empty.", nameof(value));
            if (!SimpleEmailRegex.IsMatch(value)) throw new ArgumentException("Email format is invalid.", nameof(value));
            Value = value;
        }

        public override string ToString() => Value;
    }
}
