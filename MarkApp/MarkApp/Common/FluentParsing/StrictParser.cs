using System;
using System.Collections.Generic;

namespace MarkApp.Common.FluentParsing
{
    /// <summary>
    /// Guarantees the order and amount of fields upon parsing
    /// </summary>
    public class StrictParser<TId, TValue> where TId : struct
    {
        private readonly IReadOnlyList<ISplit<TId, TValue>> m_splits;

        public static Builder Create() => new Builder();

        private StrictParser(IReadOnlyList<ISplit<TId, TValue>> splits)
        {
            m_splits = splits;
        }

        public bool TryParse(ReadOnlyMemory<TValue> data, out FieldAccessor<TId, TValue> accessor)
        {
            int currentOffset = 0;
            accessor = FieldAccessor<TId, TValue>.Empty;
            List<Field<TId, TValue>> result = new List<Field<TId, TValue>>(m_splits.Count);

            Action<Field<TId, TValue>> HandleSplit = (Field<TId, TValue> field) =>
            {
                result.Add(field);
            };

            for (int i = 0; i < m_splits.Count; i++)
            {
                SplitResult splitResult = m_splits[i].Split(data, currentOffset, HandleSplit);

                if (splitResult.IsFail)
                    return false;

                if (splitResult.SplitStart != currentOffset)
                    return false;

                currentOffset = splitResult.SplitEnd;
            }

            accessor = new FieldAccessor<TId, TValue>(result);
            return true;
        }

        public class Builder
        {
            private List<ISplit<TId, TValue>> m_splits;

            public Builder() => m_splits = new List<ISplit<TId, TValue>>();

            public StrictParser<TId, TValue> Build() => new StrictParser<TId, TValue>(m_splits);

            public Builder Add(ISplit<TId, TValue> split)
            {
                m_splits.Add(split);
                return this;
            }
        }
    }
}
