using System;
using System.Collections.Generic;

namespace MarkApp.Common.FluentParsing
{
    public class FieldAccessor<TId, TValue> where TId : struct
    {
        private readonly IReadOnlyList<Field<TId, TValue>> m_fields;

        public FieldAccessor(IReadOnlyList<Field<TId, TValue>> fields)
        {
            m_fields = fields;
        }

        public static FieldAccessor<TId, TValue> Empty => new (Array.Empty<Field<TId, TValue>>());

        public Field<TId, TValue> this[TId id]
        {
            get
            {
                for (int i = 0; i < m_fields.Count; i++)
                    if (Comparer<TId>.Default.Compare(m_fields[i].Id, id) == 0)
                        return m_fields[i];

                return Field<TId, TValue>.Empty;
            }
        }

        public Field<TId, TValue> this[int index]
        {
            get => m_fields[index];
        }
    }
}
