using System;

namespace MarkApp.Common.FluentParsing.Splits
{
    public class PrefixSplit<TId, TValue> : ISplit<TId, TValue> where TId : struct
    {
        public const int UNDEFINED_LENGTH = -1;

        private readonly TId m_id;
        private readonly ReadOnlyMemory<TValue> m_prefix;
        private readonly int m_length;

        public PrefixSplit(TId id, ReadOnlyMemory<TValue> prefix)
            : this(id, prefix, UNDEFINED_LENGTH)
        { }

        public PrefixSplit(TId id, ReadOnlyMemory<TValue> prefix, int lengthAfterPrefix)
        {
            if (prefix.IsEmpty)
                throw new ArgumentException("Can not be empty", nameof(prefix));

            if (lengthAfterPrefix < UNDEFINED_LENGTH)
                throw new ArgumentOutOfRangeException(nameof(lengthAfterPrefix));

            m_prefix = prefix;
            m_length = lengthAfterPrefix;
            m_id = id;
        }

        public SplitResult Split(ReadOnlyMemory<TValue> data, int offset, Action<Field<TId, TValue>> OnSplit)
        {
            int length = (m_length == UNDEFINED_LENGTH) ? data.Length - offset : m_length;
            int start = Utils.FindIndex(data.Span, m_prefix.Span, offset);
            int end = start + m_prefix.Length + length;

            if (start < 0)
                return SplitResult.Fail(offset);

            if (end > data.Length)
                end = data.Length;

            OnSplit(new Field<TId, TValue>(m_id, data.Slice(start, end - start)));
            return SplitResult.Success(offset, start, end);
        }

    }
}