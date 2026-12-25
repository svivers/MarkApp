using System;

namespace MarkApp.Common.FluentParsing.Splits
{
    public class TrimSplit<TId, TValue> : ISplit<TId, TValue> where TId : struct
    {
        private readonly ISplit<TId, TValue> m_split;
        private readonly int m_startTrimLength;
        private readonly int m_endTrimLength;

        public TrimSplit(ISplit<TId, TValue> split, int startTrimLength, int endTrimLength)
        {
            if (split == null)
                throw new ArgumentNullException(nameof(split));

            if (startTrimLength < 0)
                throw new ArgumentOutOfRangeException(nameof(startTrimLength));

            if (endTrimLength < 0)
                throw new ArgumentOutOfRangeException(nameof(endTrimLength));

            m_split = split;
            m_startTrimLength = startTrimLength;
            m_endTrimLength = endTrimLength;
        }

        public SplitResult Split(ReadOnlyMemory<TValue> data, int offset, Action<Field<TId, TValue>> OnSplit)
        {
            ReadOnlyMemory<TValue> resultToTrim = ReadOnlyMemory<TValue>.Empty;
            TId id = default;
            SplitResult splitResult = m_split.Split(data, offset, (Field<TId, TValue> x) => { resultToTrim = x.Value; id = x.Id; });
            int totalTrimLength = m_startTrimLength + m_endTrimLength;

            if (totalTrimLength < resultToTrim.Length)
            {
                resultToTrim = resultToTrim.Slice(0, resultToTrim.Length - m_endTrimLength);
                resultToTrim = resultToTrim.Slice(m_startTrimLength, resultToTrim.Length - m_startTrimLength);
                OnSplit(new Field<TId, TValue>(id, resultToTrim));
                return splitResult;
            }

            return splitResult;
        }
    }
}