namespace MarkApp.Common
{
    public class Error
    {
        private readonly string m_message;

        internal Error(string message)
        {
            m_message = message;
        }

        public static bool operator ==(Error? left, Error? right) => left != null && right != null && left.Equals(right);

        public static bool operator !=(Error? left, Error? right) => left != null && right != null && !left.Equals(right);

        public override string ToString()
        {
            return m_message;
        }

        // totally intentional
        // allow same messages and compare by using the Errors
        public override bool Equals(object? obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
