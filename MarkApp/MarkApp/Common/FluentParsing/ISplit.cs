using System;

namespace MarkApp.Common.FluentParsing
{
    public interface ISplit<TId, TValue> where TId : struct
    {
        SplitResult Split(ReadOnlyMemory<TValue> data, int offset, Action<Field<TId, TValue>> OnSplit);
    }
}