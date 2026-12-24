using System;

namespace MarkApp.Common.FluentParsing.Splits
{
    public class LengthSplit<TId, TValue> : ISplit<TId, TValue> where TId : struct
    {
        private readonly TId m_id;
        private readonly int m_length;

        public LengthSplit(TId id, int length)
        {
            if (length < 0)
                throw new ArgumentOutOfRangeException(nameof(length));

            m_length = length;
            m_id = id;
        }

        public SplitResult Split(ReadOnlyMemory<TValue> data, int offset, Action<Field<TId, TValue>> OnSplit)
        {
            int remainingLength = data.Length - offset;

            if (remainingLength < 0)
                return SplitResult.Fail(offset);

            if (remainingLength < m_length)
            {
                OnSplit(new Field<TId, TValue>(m_id, data.Slice(offset)));
                return SplitResult.Success(offset, offset, offset + remainingLength);
            }

            OnSplit(new Field<TId, TValue>(m_id, data.Slice(offset, m_length)));
            return SplitResult.Success(offset, offset, offset + m_length);
        }

    }
}