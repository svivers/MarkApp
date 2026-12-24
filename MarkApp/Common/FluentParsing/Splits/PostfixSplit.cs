using System;

namespace MarkApp.Common.FluentParsing.Splits
{
    public class PostfixSplit<TId, TValue> : ISplit<TId, TValue> where TId : struct
    {
        public const int UNDEFINED_LENGTH = -1;

        private readonly TId m_id;
        private readonly ReadOnlyMemory<TValue> m_postfix;
        private readonly int m_length;

        public PostfixSplit(TId id, ReadOnlyMemory<TValue> postfix, int lengthBeforePostfix = UNDEFINED_LENGTH)
        {
            if (postfix.IsEmpty)
                throw new ArgumentException("Can not be empty", nameof(postfix));

            if (lengthBeforePostfix < 0 && lengthBeforePostfix != UNDEFINED_LENGTH)
                throw new ArgumentOutOfRangeException(nameof(lengthBeforePostfix));

            m_postfix = postfix;
            m_length = lengthBeforePostfix;
            m_id = id;
        }

        public SplitResult Split(ReadOnlyMemory<TValue> data, int offset, Action<Field<TId, TValue>> OnSplit)
        {
            int postfixPosition = Utils.FindIndex(data.Span, m_postfix.Span, offset);
            int length = (m_length != UNDEFINED_LENGTH) ? m_length : postfixPosition - offset;
            int start = postfixPosition - length;
            int end = postfixPosition + m_postfix.Length;

            if (postfixPosition < 0)
                return SplitResult.Fail(offset);

            if (start < 0)
                start = 0;

            OnSplit(new Field<TId, TValue>(m_id, data.Slice(start, end - start)));
            return SplitResult.Success(offset, start, end);
        }
    }
}