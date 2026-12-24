using System;

namespace MarkApp.Common.FluentParsing
{
    public readonly struct Field<TId, TValue> where TId : struct
    {
        private readonly TId m_id;
        private readonly ReadOnlyMemory<TValue> m_value;

        public Field()
        {
            m_id = default;
            m_value = ReadOnlyMemory<TValue>.Empty;
        }

        public Field(TId id, ReadOnlyMemory<TValue> value)
        {
            m_id = id;
            m_value = value;
        }

        public static Field<TId, TValue> Empty => new();

        public TId Id => m_id;
        public ReadOnlyMemory<TValue> Value => m_value;
        public bool IsEmpty => m_value.IsEmpty;
    }
}