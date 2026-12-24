using System;
using System.Collections.Generic;

namespace MarkApp.Common.FluentParsing.Splits
{
    public class TrySplit<TId, TValue> : ISplit<TId, TValue> where TId : struct
    {
        private readonly IReadOnlyList<ISplit<TId, TValue>> m_splits;

        public static Builder Create() => new Builder();

        private TrySplit(IReadOnlyList<ISplit<TId, TValue>> splits)
        {
            m_splits = splits;
        }

        public SplitResult Split(ReadOnlyMemory<TValue> data, int offset, Action<Field<TId, TValue>> OnSplit)
        {
            for (int i = 0; i < m_splits.Count; i++)
            {
                SplitResult splitResult = m_splits[i].Split(data, offset, OnSplit);

                if (splitResult.IsSuccess)
                    return splitResult;
            }

            return SplitResult.Fail(offset);
        }

        public class Builder
        {
            private List<ISplit<TId, TValue>> m_splits;

            public Builder() => m_splits = new List<ISplit<TId, TValue>>();

            public TrySplit<TId, TValue> Build() => new TrySplit<TId, TValue>(m_splits);

            public Builder Add(ISplit<TId, TValue> split)
            {
                m_splits.Add(split);
                return this;
            }
        }
    }
}
