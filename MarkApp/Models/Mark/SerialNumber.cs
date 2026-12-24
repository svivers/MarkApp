using System;

namespace MarkApp.Models.Mark
{
    public class SerialNumber
    {
        private readonly string m_value;

        public static bool TryCreate(string str, out SerialNumber? serial)
        {
            if (string.IsNullOrEmpty(str) || !AllowedCharacters.IsAllowed(str))
            {
                serial = null;
                return false;
            }

            serial = new SerialNumber(str);
            return true;
        }

        private SerialNumber(string serial)
        {
            m_value = serial;
        }

        public string AsString => m_value;
    }
}
