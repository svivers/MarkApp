namespace MarkApp.Models.Mark
{
    public class GTIN
    {
        public const int LENGTH = 14;
        public const long MAX_VALUE = 99_999_999_999_999;
        private readonly long m_gtin;

        private GTIN(long value)
        {
            m_gtin = value;
        }

        public long AsNumber => m_gtin;
        public string AsString => ToString();

        public static bool TryParse(string str, out GTIN? gtin)
        {
            if (str.Length != LENGTH || !long.TryParse(str, out long value))
            {
                gtin = null;
                return false;
            }

            gtin = new GTIN(value);
            return true;
        }

        public static bool TryParse(long number, out GTIN? gtin)
        {
            if (number < 0 || number > MAX_VALUE)
            {
                gtin = null;
                return false;
            }

            gtin = new GTIN(number);
            return true;
        }

        public override string ToString()
        {
            return m_gtin.ToString($"D{LENGTH}");
        }
    }
}
