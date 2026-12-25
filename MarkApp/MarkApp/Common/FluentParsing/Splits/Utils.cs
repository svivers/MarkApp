using System;
using System.Collections.Generic;

namespace MarkApp.Common.FluentParsing.Splits
{
    internal static class Utils
    {
        internal static int FindIndex<T>(ReadOnlySpan<T> data, ReadOnlySpan<T> value, int dataOffset)
        {
            int dataPosition = dataOffset;
            int valuePosition = 0;

            while (dataPosition < data.Length)
            {
                if (Comparer<T>.Default.Compare(data[dataPosition], value[valuePosition]) == 0)
                {
                    dataPosition++;
                    valuePosition++;

                    if (valuePosition == value.Length)
                        break;
                }
                else
                {
                    dataPosition++;
                    valuePosition = 0;
                }
            }

            if (valuePosition == value.Length)
                return dataPosition - value.Length;

            return -1;
        }
    }
}