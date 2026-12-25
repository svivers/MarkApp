using System;

namespace MarkApp.Models.Mark
{
    public class MarkingCode
    {
        private readonly MarkIdentifier m_identifier;
        private readonly CryptoTail m_tail;
        private readonly Weight? m_weight;

        public static MarkingCode Create(MarkIdentifier identifier, CryptoTail tail) => new MarkingCode(identifier, tail, null);
        public static MarkingCode Create(MarkIdentifier identifier, CryptoTail tail, Weight weight) => new MarkingCode(identifier, tail, weight);

        private MarkingCode(MarkIdentifier identifier, CryptoTail tail, Weight? weight)
        {
            m_identifier = identifier;
            m_tail = tail;
            m_weight = weight;
        }

        public MarkIdentifier Identifier => m_identifier;
        public CryptoTail Tail => m_tail;
        public Weight Weight => HasWeight ? m_weight : throw new InvalidOperationException();
        public bool HasWeight => m_weight != null;
    }
}
