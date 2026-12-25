using System;

namespace MarkApp.Services.Serialization.Mark
{
    public readonly struct MarkField
    {
        private const int UNDEFINED_LENGTH = -1;

        private readonly string m_ai;
        private readonly int m_length;
        private readonly bool m_isOptional;

        public static MarkField GS => new(AIs.Mark.GS, 1, false);
        public static MarkField Gtin => new (AIs.Mark.GTIN, 14, false);
        public static MarkField Serial => new (AIs.Mark.SERIAL, UNDEFINED_LENGTH, false);
        public static MarkField CryptoKey => new (AIs.Mark.CRYPTO_KEY, UNDEFINED_LENGTH, false);
        public static MarkField CryptoShort => new (AIs.Mark.CRYPTO_SHORT, UNDEFINED_LENGTH, false);
        public static MarkField CryptoValue => new (AIs.Mark.CRYPTO_VALUE, UNDEFINED_LENGTH, false);
        public static MarkField Weight => new (AIs.Mark.WEIGHT, 6, true);

        private MarkField(string ai, int length, bool isOptional)
        {
            m_ai = ai;
            m_length = length;
            m_isOptional = isOptional;
        }

        public ReadOnlyMemory<char> AI => m_ai.AsMemory();
        public int Length => (m_length != UNDEFINED_LENGTH) ? m_length : throw new InvalidOperationException("Length is undefined");
        public bool IsOptional => m_isOptional;

        public static bool operator ==(MarkField left, MarkField right) => left.Equals(right);
        public static bool operator !=(MarkField left, MarkField right) => !left.Equals(right);

        public override bool Equals(object? obj)
        {
            if (obj is MarkField field)
                return field.m_ai == m_ai;

            return false;
        }

        public override int GetHashCode()
        {
            return m_ai.GetHashCode();
        }
    }
}
