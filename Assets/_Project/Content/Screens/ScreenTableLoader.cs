using System;
using System.Collections.Generic;
using Cybertrap.Core.Screens;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Cybertrap.Content.Screens
{
    /// <summary>Reads screens.json. The table itself checks its values.</summary>
    public static class ScreenTableLoader
    {
        private const int SupportedSchemaVersion = 1;

        // An unknown field or role is an error: it is almost always a typo in the data file.
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            MissingMemberHandling = MissingMemberHandling.Error,
            Converters = { new StringEnumConverter { AllowIntegerValues = false } },
        };

        public static ScreenTableLoadResult Load(string json)
        {
            ScreenTableJson file;
            try
            {
                file = JsonConvert.DeserializeObject<ScreenTableJson>(json ?? string.Empty, Settings);
            }
            catch (JsonException exception)
            {
                return ScreenTableLoadResult.Failure("invalid JSON: " + exception.Message);
            }

            if (file == null)
            {
                return ScreenTableLoadResult.Failure("the file is empty");
            }

            if (file.SchemaVersion != SupportedSchemaVersion)
            {
                return ScreenTableLoadResult.Failure($"schemaVersion must be {SupportedSchemaVersion}");
            }

            try
            {
                return ScreenTableLoadResult.Success(Build(file));
            }
            catch (ArgumentException exception)
            {
                return ScreenTableLoadResult.Failure(exception.Message);
            }
        }

        private static ScreenTable Build(ScreenTableJson file)
        {
            var screens = new List<ScreenDefinition>();
            foreach (ScreenTableJson.ScreenJson screen in file.Screens ?? new List<ScreenTableJson.ScreenJson>())
            {
                screens.Add(new ScreenDefinition(
                    screen.Id, screen.Scene, screen.Key, screen.Roles, screen.UnlockAct, screen.TextKey,
                    screen.LockedTextKey));
            }

            return new ScreenTable(screens);
        }
    }
}
