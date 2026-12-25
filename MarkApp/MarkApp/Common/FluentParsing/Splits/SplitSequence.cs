using System;
using System.Collections.Generic;

namespace MarkApp.Common.FluentParsing.Splits
{
    public class SplitSequence<TId, TValue> : ISplit<TId, TValue> where TId : struct
    {
        private readonly IReadOnlyList<ISplit<TId, TValue>> m_splits;

        public static Builder Create() => new Builder();

        private SplitSequence(IReadOnlyList<ISplit<TId, TValue>> splits)
        {
            m_splits = splits;
        }

        public SplitResult Split(ReadOnlyMemory<TValue> data, int offset, Action<Field<TId, TValue>> OnSplit)
        {
            int currentOffset = offset;
            int splitStart = offset;
            SplitResult splitResult = SplitResult.Fail(offset);
            List<Field<TId, TValue>> fields = new List<Field<TId, TValue>>();
            Action<Field<TId, TValue>> handleSplit = (Field<TId, TValue> x) =>
            {
                fields.Add(x);
            };

            if (m_splits.Count == 0)
                return splitResult;

            for (int i = 0; i < m_splits.Count; i++)
            {
                splitResult = m_splits[i].Split(data, currentOffset, handleSplit);

                if (splitResult.IsFail)
                    return SplitResult.Fail(offset);

                if (i == 0)
                    splitStart = splitResult.SplitStart;

                currentOffset = splitResult.SplitEnd;
            }

            for (int i = 0; i < fields.Count; i++)
                OnSplit(fields[i]);

            return SplitResult.Success(offset, splitStart, splitResult.SplitEnd);
        }

        public class Builder
        {
            private readonly List<ISplit<TId, TValue>> m_splits;

            public Builder() => m_splits = new List<ISplit<TId, TValue>>();

            public SplitSequence<TId, TValue> Build() => new SplitSequence<TId, TValue>(m_splits);

            public Builder Add(ISplit<TId, TValue> split)
            {
                m_splits.Add(split);
                return this;
            }
        }
    }
}