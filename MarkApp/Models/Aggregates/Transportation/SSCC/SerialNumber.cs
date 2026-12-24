using System;

namespace MarkApp.Models.Aggregates.SSCC
{
    public readonly struct SerialNumber
    {
        public const int DIGIT_COUNT = 7;
        public const int MAX_VALUE = 9_999_999;

        private readonly int m_value;

        public SerialNumber(int value)
        {
            if (value < 0 || value > MAX_VALUE)
                throw new ArgumentOutOfRangeException(nameof(value));

            m_value = value;
        }

        public int Value => m_value;
    }
}
