using System;

namespace MarkApp.Common.FluentParsing.Splits
{
    public class BetweenSplit<TId, TValue> : ISplit<TId, TValue> where TId : struct
    {
        private readonly TId m_id;
        private readonly ReadOnlyMemory<TValue> m_prefix;
        private readonly ReadOnlyMemory<TValue> m_postfix;

        public BetweenSplit(TId id, ReadOnlyMemory<TValue> prefix, ReadOnlyMemory<TValue> postfix)
        {
            if (prefix.IsEmpty)
                throw new ArgumentException("Can not be empty", nameof(prefix));

            if (postfix.IsEmpty)
                throw new ArgumentException("Can not be empty", nameof(postfix));

            m_id = id;
            m_prefix = prefix;
            m_postfix = postfix;
        }

        public SplitResult Split(ReadOnlyMemory<TValue> data, int offset, Action<Field<TId, TValue>> OnSplit)
        {
            int prefixStart = Utils.FindIndex(data.Span, m_prefix.Span, offset);
            int postfixStart = Utils.FindIndex(data.Span, m_postfix.Span, prefixStart + m_prefix.Length);
            int length = postfixStart - prefixStart + m_postfix.Length;

            if (prefixStart < 0 || postfixStart < 0)
                return SplitResult.Fail(offset);

            OnSplit(new Field<TId, TValue>(m_id, data.Slice(prefixStart, length)));
            return SplitResult.Success(offset, prefixStart, prefixStart + length);
        }
    }
}