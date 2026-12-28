using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Architecture
{
    /// <summary>
    /// Keeps the module rules of CONVENTIONS section 2 true: who may reference whom, and which
    /// modules never see the engine. A new module is added to the table below and to CONVENTIONS.
    /// </summary>
    public sealed class AsmdefRulesTests
    {
        private const string ProjectPrefix = "Cybertrap.";
        private const string TestsPrefix = "Cybertrap.Tests.";
        private const string ScreensPrefix = "Cybertrap.Screens.";
        private const string SandboxPrefix = "Cybertrap.Sandbox.";
        private const string EditorSuffix = ".Editor";
        private const string AppModule = "Cybertrap.App";
        private const string CoreModule = "Cybertrap.Core";
        private const string ContentModule = "Cybertrap.Content";
        private const string DevToolsModule = "Cybertrap.DevTools";
        private const string DevToolsOnlyIn = "UNITY_EDITOR || DEVELOPMENT_BUILD";

        private static readonly string[] OnlyCore = { CoreModule };
        private static readonly string[] CoreAndUi = { CoreModule, "Cybertrap.UI" };

        private static readonly Dictionary<string, string[]> AllowedReferences = new()
        {
            [CoreModule] = Array.Empty<string>(),
            ["Cybertrap.Simulation"] = OnlyCore,
            ["Cybertrap.Scenario"] = OnlyCore,
            ["Cybertrap.Economy"] = OnlyCore,
            [ContentModule] = OnlyCore,
            [DevToolsModule] = new[] { CoreModule, "Cybertrap.Simulation", ContentModule },
            ["Cybertrap.UI"] = OnlyCore,
            ["Cybertrap.UI.Editor"] = CoreAndUi,
            ["Cybertrap.Session"] = new[]
            {
                CoreModule, "Cybertrap.Simulation", "Cybertrap.Scenario", "Cybertrap.Economy", "Cybertrap.Content"
            },
            ["Cybertrap.Multiplayer"] = new[]
            {
                CoreModule, "Cybertrap.Simulation", "Cybertrap.Scenario", "Cybertrap.Economy", "Cybertrap.Content",
                "Cybertrap.Session"
            },
        };

        private static readonly string[] EngineFreeModules =
        {
            CoreModule, "Cybertrap.Simulation", "Cybertrap.Scenario", "Cybertrap.Economy", ContentModule,
            "Cybertrap.Session"
        };

        private static IReadOnlyList<AsmdefInfo> Modules()
        {
            return AsmdefCatalog.LoadProjectAsmdefs()
                .Where(asmdef => asmdef.Name.StartsWith(ProjectPrefix, StringComparison.Ordinal))
                .ToList();
        }

        // Screens and sandboxes are looked up by prefix, tests and the App module may reference anything.
        private static bool TryGetAllowed(string module, out string[] allowed)
        {
            allowed = null;
            // The editor tools of a screen also see their own screen.
            if (module.StartsWith(ScreensPrefix, StringComparison.Ordinal)
                && module.EndsWith(EditorSuffix, StringComparison.Ordinal))
            {
                string screen = module.Substring(0, module.Length - EditorSuffix.Length);
                allowed = new[] { CoreModule, "Cybertrap.UI", screen };
                return true;
            }

            if (module.StartsWith(ScreensPrefix, StringComparison.Ordinal)
                || module.StartsWith(SandboxPrefix, StringComparison.Ordinal))
            {
                allowed = CoreAndUi;
                return true;
            }

            return AllowedReferences.TryGetValue(module, out allowed);
        }

        private static bool IsUnrestricted(string module)
        {
            return module == AppModule || module.StartsWith(TestsPrefix, StringComparison.Ordinal);
        }

        [Test]
        public void Catalog_ProjectAssets_ContainsTheCoreModule()
        {
            bool found = Modules().Any(asmdef => asmdef.Name == CoreModule);

            Assert.That(found, Is.True, "Cybertrap.Core.asmdef was not found under Assets/_Project.");
        }

        [Test]
        public void Asmdef_EveryModule_IsDeclaredInTheRules()
        {
            List<string> unknown = Modules()
                .Select(asmdef => asmdef.Name)
                .Where(name => !IsUnrestricted(name) && !TryGetAllowed(name, out _))
                .ToList();

            Assert.That(unknown, Is.Empty,
                "Add these modules to the rules table and to CONVENTIONS section 2: " + string.Join(", ", unknown));
        }

        [Test]
        public void Asmdef_Module_ReferencesOnlyAllowedModules()
        {
            var violations = new List<string>();
            foreach (AsmdefInfo asmdef in Modules())
            {
                if (IsUnrestricted(asmdef.Name) || !TryGetAllowed(asmdef.Name, out string[] allowed))
                {
                    continue;
                }

                violations.AddRange(asmdef.References
                    .Where(reference => reference.StartsWith(ProjectPrefix, StringComparison.Ordinal))
                    .Where(reference => !allowed.Contains(reference))
                    .Select(reference => asmdef.Name + " must not reference " + reference));
            }

            Assert.That(violations, Is.Empty, string.Join("; ", violations));
        }

        [Test]
        public void Asmdef_EngineFreeModule_HasNoEngineReferences()
        {
            List<string> violations = Modules()
                .Where(asmdef => EngineFreeModules.Contains(asmdef.Name) && !asmdef.NoEngineReferences)
                .Select(asmdef => asmdef.Name + " must set noEngineReferences to true")
                .ToList();

            Assert.That(violations, Is.Empty, string.Join("; ", violations));
        }

        [Test]
        public void Asmdef_DevTools_IsNeverReferenced()
        {
            List<string> violations = Modules()
                .Where(asmdef => asmdef.Name != DevToolsModule && asmdef.References.Contains(DevToolsModule))
                .Select(asmdef => asmdef.Name + " must not reference " + DevToolsModule)
                .ToList();

            Assert.That(violations, Is.Empty, "A release build leaves DevTools out, so nothing may depend on it. " + string.Join("; ", violations));
        }

        [Test]
        public void Asmdef_DevTools_IsCompiledOnlyInTheEditorAndDevelopmentBuilds()
        {
            AsmdefInfo devTools = Modules().Single(asmdef => asmdef.Name == DevToolsModule);

            Assert.That(devTools.DefineConstraints, Is.EqualTo(new[] { DevToolsOnlyIn }));
        }
    }
}
