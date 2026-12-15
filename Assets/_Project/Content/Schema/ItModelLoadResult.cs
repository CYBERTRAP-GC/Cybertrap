using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Content.Schema
{
    /// <summary>Either a model, or the list of what is wrong with the file.</summary>
    public sealed class ItModelLoadResult
    {
        private ItModelLoadResult(ItModel model, IReadOnlyList<string> errors)
        {
            Model = model;
            Errors = errors;
        }

        /// <summary>The model, or null when the file could not be loaded.</summary>
        public ItModel Model { get; }

        public IReadOnlyList<string> Errors { get; }

        public bool IsSuccess => Model != null;

        public static ItModelLoadResult Success(ItModel model)
        {
            return new ItModelLoadResult(model, new string[0]);
        }

        public static ItModelLoadResult Failure(IReadOnlyList<string> errors)
        {
            return new ItModelLoadResult(null, errors);
        }
    }
}
