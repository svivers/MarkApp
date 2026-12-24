using System;

namespace MarkApp.Models.Mark
{
    public class CryptoTail
    {
        private readonly string m_key;
        private readonly string m_value;
        private readonly bool m_isShort;

        public static bool TryCreateShort(string key, out CryptoTail? tail)
        {
            if (string.IsNullOrEmpty(key) || !AllowedCharacters.IsAllowed(key))
            {
                tail = null;
                return false;
            }

            tail = new CryptoTail(key, string.Empty, true);
            return true;
        }

        public static bool TryCreateFull(string key, string value, out CryptoTail? tail)
        {
            if (string.IsNullOrEmpty(key) || !AllowedCharacters.IsAllowed(key) || string.IsNullOrEmpty(value) || !AllowedCharacters.IsAllowed(value))
            {
                tail = null;
                return false;
            }

            tail = new CryptoTail(key, value, false);
            return true;
        }

        private CryptoTail(string key, string value, bool isShort)
        {
            m_key = key;
            m_value = value;
            m_isShort = isShort;
        }

        public string KeyAsString => m_key;
        public string ValueAsString => IsFull ? m_value : throw new InvalidOperationException("Can not access value of a short key");
        public bool IsShort => m_isShort;
        public bool IsFull => !m_isShort;
        public string AsString => ToString();

        public override string ToString()
        {
            if (m_isShort)
                return m_key;
            else
                return m_key + m_value;
        }
    }
}
