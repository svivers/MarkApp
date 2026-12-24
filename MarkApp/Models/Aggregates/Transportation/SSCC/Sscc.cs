using System;

namespace MarkApp.Models.Aggregates.SSCC
{
    // https://gs1md.org/ru/definirea-cifrei-de-control
    public class Sscc
    {
        public const int LENGTH = 18;
        
        private readonly ExtentionDigit m_extentionDigit;
        private readonly PrefixGS1 m_prefixGs1;
        private readonly SerialNumber m_serialNumber;
        private readonly int m_checkSum;
        private readonly long m_asNumber;

        public Sscc(ExtentionDigit digit, PrefixGS1 prefix, SerialNumber serial)
        {
            m_extentionDigit = digit;
            m_prefixGs1 = prefix;
            m_serialNumber = serial;
            m_checkSum = GetChecksum(digit, prefix, serial);
            m_asNumber = ToNumber(digit, prefix, serial);
            m_asNumber *= 10;
            m_asNumber += m_checkSum;
        }

        public ExtentionDigit ExtentionDigit => m_extentionDigit;
        public PrefixGS1 PrefixGS1 => m_prefixGs1;
        public SerialNumber SerialNumber => m_serialNumber;
        public int CheckSum => m_checkSum;
        public long AsNumber => m_asNumber;
        public string AsString => ToString();

        public static int GetChecksum(ExtentionDigit extentionDigit, PrefixGS1 prefix, SerialNumber serial)
        {
            long number = ToNumber(extentionDigit, prefix, serial);
            int oddSum = 0;
            int evenSum = 0;
            int digit = 0;

            for (int i = 1; i < LENGTH + 1; i++)
            {
                digit = (int)(number % 10);
                number /= 10;

                if (i % 2 == 0)
                    evenSum += digit;
                else
                    oddSum += digit;
            }

            digit = (3 * oddSum + evenSum) % 10;

            if (digit == 0)
                return 0;

            return 10 - digit;
        }

        private static long ToNumber(ExtentionDigit digit, PrefixGS1 prefix, SerialNumber serial)
        {
            long number = digit.Value;
            number *= (int)Math.Pow(10, PrefixGS1.DIGIT_COUNT);
            number += prefix.Value;
            number *= (int)Math.Pow(10, SerialNumber.DIGIT_COUNT);
            number += serial.Value;
            return number;
        }

        public override string ToString()
        {
            return m_asNumber.ToString($"D{LENGTH}");
        }
    }
}
