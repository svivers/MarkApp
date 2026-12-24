using System;

namespace MarkApp.Models.Aggregates.Transportation
{
    public class PackageIdentifier
    {
        public const int MIN_LENGTH = 18;
        public const int MAX_LENGTH = 74;

        private readonly string m_value;
        private readonly IdentifierType m_type;

        public PackageIdentifier(string value, IdentifierType type)
        {
            if (value.Length < MIN_LENGTH || value.Length > MAX_LENGTH)
                throw new ArgumentException($"Length must be in range from {MIN_LENGTH} to {MAX_LENGTH}");

            m_value = value;
            m_type = type;
        }

        public string Value => m_value;
        public IdentifierType Type => m_type;
    }
}
