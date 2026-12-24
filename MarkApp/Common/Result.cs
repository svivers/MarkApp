using System;

namespace MarkApp.Common
{
    public class Result<TValue, TError> where TError : Error
    {
        private readonly bool m_isValid;
        private readonly TValue m_value;
        private readonly TError m_error;

        private Result(TValue value, TError error, bool isValid)
        {
            m_value = value;
            m_error = error;
            m_isValid = isValid;
        }

        public bool IsValid => m_isValid;
        public bool IsError => !m_isValid;
        public TValue Value => IsValid ? m_value : throw new InvalidOperationException($"Can not read {nameof(Value)} when {nameof(IsError)}");
        public TError Error => IsError ? m_error : throw new InvalidOperationException($"Can not read {nameof(Error)} when {nameof(IsValid)}");

        public static Result<TValue, TError> Valid(TValue value) => new Result<TValue, TError>(value, default, true);
        public static Result<TValue, TError> Invalid(TError error) => new Result<TValue, TError>(default, error, false);
        public static implicit operator Result<TValue, TError>(TValue value) => Result<TValue, TError>.Valid(value);
        public static implicit operator Result<TValue, TError>(TError error) => Result<TValue, TError>.Invalid(error);
    }

    public class Result<TError> where TError : Error
    {
        private readonly bool m_isValid;
        private readonly TError m_error;

        private Result(TError error, bool isValid)
        {
            m_error = error;
            m_isValid = isValid;
        }

        public bool IsValid => m_isValid;
        public bool IsError => !m_isValid;
        public TError Error => IsError ? m_error : throw new InvalidOperationException($"Can not read {nameof(Error)} when {nameof(IsValid)}");

        public static Result<TError> Valid() => new Result<TError>(default, true);
        public static Result<TError> Invalid(TError error) => new Result<TError>(error, false);
        public static implicit operator Result<TError>(TError error) => Result<TError>.Invalid(error);
    }
}
