using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Cybertrap.Content.Schema
{
    /// <summary>Turns the text of an IT model file into objects, or says why it cannot.</summary>
    public static class ItModelJsonReader
    {
        // An unknown field is an error: it is almost always a typo in the data file.
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            MissingMemberHandling = MissingMemberHandling.Error,
            NullValueHandling = NullValueHandling.Ignore,
            Converters = { new StringEnumConverter { AllowIntegerValues = false } },
        };

        public static bool TryRead(string json, out ItModelJson model, out string error)
        {
            model = null;
            error = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                error = "the file is empty";
                return false;
            }

            try
            {
                model = JsonConvert.DeserializeObject<ItModelJson>(json, Settings);
            }
            catch (JsonException exception)
            {
                error = "invalid JSON: " + exception.Message;
                return false;
            }

            if (model == null)
            {
                error = "the file does not contain an IT model";
                return false;
            }

            return true;
        }
    }
}
