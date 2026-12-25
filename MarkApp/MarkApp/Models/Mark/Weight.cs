using System;

namespace MarkApp.Models.Mark
{
    public class Weight
    {
        public const float MAX_VALUE = 999.999f;
        public const int LENGTH = 6;
        private float m_kilos;

        public Weight(float kilos)
        {
            if (kilos < 0 && kilos > MAX_VALUE)
                throw new ArgumentOutOfRangeException(nameof(kilos));

            m_kilos = kilos;
        }

        public float Value => m_kilos;
        public string AsString => ToString();

        public static bool TryParse(string value, out Weight? weight)
        {
            if (value.Length != LENGTH)
            {
                weight = null;
                return false;
            }

            if (!int.TryParse(value, out int number))
            {
                weight = null;
                return false;
            }

            weight = new Weight((float)number / 1000f);
            return true;
        }

        public override string ToString()
        {
            int number = (int)(m_kilos * 1000);
            return number.ToString($"D{LENGTH}");
        }
    }
}
