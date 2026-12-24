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

        public static bool operator ==(PackageIdentifier left, PackageIdentifier right) => left.Equals(right);
        public static bool operator !=(PackageIdentifier left, PackageIdentifier right) => !left.Equals(right);

        public override bool Equals(object? obj)
        {
            if (obj is PackageIdentifier identifier)
                return identifier.m_value == m_value && identifier.m_type == m_type;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(m_value, m_type);
        }
    }
}
