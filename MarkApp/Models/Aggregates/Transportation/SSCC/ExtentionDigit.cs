using System;

namespace MarkApp.Models.Aggregates.SSCC
{
    public readonly struct ExtentionDigit
    {
        public const int MAX = 9;
        public const int MIN = 0;

        private readonly int m_value;

        public ExtentionDigit(int value)
        {
            if (value < MIN || value > MAX)
                throw new ArgumentOutOfRangeException(nameof(value));

            m_value = value;
        }

        public int Value => m_value;
    }
}
