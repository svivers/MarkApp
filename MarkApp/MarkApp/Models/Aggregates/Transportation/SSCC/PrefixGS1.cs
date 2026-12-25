using System;

namespace MarkApp.Models.Aggregates.SSCC
{
    public readonly struct PrefixGS1
    {
        public const int DIGIT_COUNT = 9;
        public const int MAX_VALUE = 999_999_999;

        private readonly int m_value;

        public PrefixGS1(int value)
        {
            if (value < 0 || value > MAX_VALUE)
                throw new ArgumentOutOfRangeException(nameof(value));

            m_value = value;
        }

        public int Value => m_value;
    }
}
