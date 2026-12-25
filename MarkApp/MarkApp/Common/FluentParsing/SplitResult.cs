using System;

namespace MarkApp.Common.FluentParsing
{
    public readonly struct SplitResult
    {
        private readonly int m_offset;
        private readonly int m_splitStart;
        private readonly int m_splitEnd;
        private readonly bool m_isSuccess;

        public static SplitResult Fail(int offset) => new SplitResult(offset, 0, 0, false);
        public static SplitResult Success(int offset, int splitStart, int splitEnd) => new SplitResult(offset, splitStart, splitEnd, true);

        private SplitResult(int offset, int splitStart, int splitEnd, bool isSuccess)
        {
            m_offset = offset;
            m_splitStart = splitStart;
            m_splitEnd = splitEnd;
            m_isSuccess = isSuccess;
        }

        public bool IsSuccess => m_isSuccess;
        public bool IsFail => !m_isSuccess;
        public int Offset => m_offset;
        public int SplitStart => IsSuccess ? m_splitStart : throw new InvalidOperationException();
        public int SplitEnd => IsSuccess ? m_splitEnd : throw new InvalidOperationException();
    }
}