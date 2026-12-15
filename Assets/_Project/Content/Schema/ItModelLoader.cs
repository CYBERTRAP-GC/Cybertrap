namespace Cybertrap.Content.Schema
{
    /// <summary>Reads, checks and builds an IT model from the text of its file.</summary>
    public static class ItModelLoader
    {
        public static ItModelLoadResult Load(string json)
        {
            if (!ItModelJsonReader.TryRead(json, out ItModelJson file, out string error))
            {
                return ItModelLoadResult.Failure(new[] { error });
            }

            var errors = ItModelValidator.Validate(file);
            return errors.Count > 0
                ? ItModelLoadResult.Failure(errors)
                : ItModelLoadResult.Success(ItModelBuilder.Build(file));
        }
    }
}
