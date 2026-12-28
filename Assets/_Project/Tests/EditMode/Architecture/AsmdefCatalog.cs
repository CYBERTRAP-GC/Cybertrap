using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace Cybertrap.Tests.EditMode.Architecture
{
    /// <summary>One assembly definition of the project, with its references resolved to names.</summary>
    internal sealed class AsmdefInfo
    {
        public AsmdefInfo(
            string name, IReadOnlyList<string> references, bool noEngineReferences, IReadOnlyList<string> defineConstraints)
        {
            Name = name;
            References = references;
            NoEngineReferences = noEngineReferences;
            DefineConstraints = defineConstraints;
        }

        public string Name { get; }
        public IReadOnlyList<string> References { get; }
        public bool NoEngineReferences { get; }
        public IReadOnlyList<string> DefineConstraints { get; }
    }

    /// <summary>
    /// Reads the .asmdef files under Assets/_Project. Unity writes references as "GUID:..." when
    /// they are edited in the Inspector, so those are turned back into names through the .meta files.
    /// </summary>
    internal static class AsmdefCatalog
    {
        private const string ProjectFolder = "_Project";
        private const string AsmdefPattern = "*.asmdef";
        private const string MetaExtension = ".meta";
        private const string MetaGuidKey = "guid:";
        private const string GuidPrefix = "GUID:";

        // Property names match the keys of the .asmdef JSON, without regard to case.
        private sealed class AsmdefJson
        {
            public string Name { get; set; }
            public string[] References { get; set; }
            public bool NoEngineReferences { get; set; }
            public string[] DefineConstraints { get; set; }
        }

        public static IReadOnlyList<AsmdefInfo> LoadProjectAsmdefs()
        {
            string root = Path.Combine(DataFiles.AssetsDirectory, ProjectFolder);
            string[] files = Directory.GetFiles(root, AsmdefPattern, SearchOption.AllDirectories);
            Dictionary<string, AsmdefJson> byPath = files.ToDictionary(path => path, ReadJson);
            Dictionary<string, string> guidToName = MapGuidsToNames(byPath);
            return byPath.Values.Select(json => ToInfo(json, guidToName)).ToList();
        }

        private static AsmdefJson ReadJson(string path)
        {
            return JsonConvert.DeserializeObject<AsmdefJson>(File.ReadAllText(path));
        }

        private static Dictionary<string, string> MapGuidsToNames(Dictionary<string, AsmdefJson> byPath)
        {
            var guidToName = new Dictionary<string, string>();
            foreach (KeyValuePair<string, AsmdefJson> entry in byPath)
            {
                string guid = ReadGuid(entry.Key + MetaExtension);
                if (guid != null)
                {
                    guidToName[guid] = entry.Value.Name;
                }
            }

            return guidToName;
        }

        private static string ReadGuid(string metaPath)
        {
            if (!File.Exists(metaPath))
            {
                return null;
            }

            string line = File.ReadLines(metaPath).FirstOrDefault(l => l.StartsWith(MetaGuidKey, StringComparison.Ordinal));
            return line?.Substring(MetaGuidKey.Length).Trim();
        }

        private static AsmdefInfo ToInfo(AsmdefJson json, Dictionary<string, string> guidToName)
        {
            IEnumerable<string> references = json.References ?? Array.Empty<string>();
            List<string> names = references.Select(reference => ResolveName(reference, guidToName)).ToList();
            return new AsmdefInfo(json.Name, names, json.NoEngineReferences, json.DefineConstraints ?? Array.Empty<string>());
        }

        // A GUID that is not ours (a Unity or package assembly) stays as written: the rules ignore it.
        private static string ResolveName(string reference, Dictionary<string, string> guidToName)
        {
            if (!reference.StartsWith(GuidPrefix, StringComparison.Ordinal))
            {
                return reference;
            }

            string guid = reference.Substring(GuidPrefix.Length);
            return guidToName.TryGetValue(guid, out string name) ? name : reference;
        }
    }
}
