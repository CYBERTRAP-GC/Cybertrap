using System.Collections.Generic;

namespace Cybertrap.Content.Alerts
{
    /// <summary>Either the content of an alert file, or the list of what is wrong with it.</summary>
    public sealed class AlertLoadResult<T> where T : class
    {
        private AlertLoadResult(T value, IReadOnlyList<string> errors)
        {
            Value = value;
            Errors = errors;
        }

        /// <summary>The content, or null when the file could not be read.</summary>
        public T Value { get; }

        public IReadOnlyList<string> Errors { get; }

        public bool IsSuccess => Value != null;

        public static AlertLoadResult<T> Success(T value)
        {
            return new AlertLoadResult<T>(value, new string[0]);
        }

        public static AlertLoadResult<T> Failure(IReadOnlyList<string> errors)
        {
            return new AlertLoadResult<T>(null, errors);
        }
    }
}
