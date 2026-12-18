using System.Collections.Generic;

namespace Cybertrap.Content.Balance
{
    /// <summary>Either the settings of one balance domain, or the list of what is wrong with its files.</summary>
    public sealed class BalanceLoadResult<T> where T : class
    {
        private BalanceLoadResult(T settings, IReadOnlyList<string> errors)
        {
            Settings = settings;
            Errors = errors;
        }

        /// <summary>The settings, or null when the files could not be loaded.</summary>
        public T Settings { get; }

        public IReadOnlyList<string> Errors { get; }

        public bool IsSuccess => Settings != null;

        public static BalanceLoadResult<T> Success(T settings)
        {
            return new BalanceLoadResult<T>(settings, new string[0]);
        }

        public static BalanceLoadResult<T> Failure(IReadOnlyList<string> errors)
        {
            return new BalanceLoadResult<T>(null, errors);
        }
    }
}
