using Cybertrap.Content.Schema;

namespace Cybertrap.Tests.EditMode.Model
{
    /// <summary>The small valid IT model file shared by the loader and validator tests.</summary>
    internal static class ItModelSample
    {
        private const string RelativePath = "_Project/Tests/EditMode/Model/TestData/it-model.test-data.json";

        public static string Json()
        {
            return DataFiles.Read(RelativePath);
        }

        /// <summary>A fresh copy on every call, so a test can change it freely.</summary>
        public static ItModelJson Model()
        {
            ItModelJsonReader.TryRead(Json(), out ItModelJson model, out _);
            return model;
        }
    }
}
