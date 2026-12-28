using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Cybertrap.Tests.EditMode;
using Cybertrap.Tests.EditMode.Architecture;
using NUnit.Framework;

namespace Cybertrap.Tests.Dotnet
{
    /// <summary>
    /// Runs under dotnet only. The projects of dotnet/ are written by hand: these checks fail when
    /// they drift from the Unity assemblies, or when a file was added without opening Unity.
    /// </summary>
    public sealed class ProjectFilesTests
    {
        private static string RepositoryRoot => Path.GetDirectoryName(DataFiles.AssetsDirectory);
        private static string ModulesRoot => Path.Combine(DataFiles.AssetsDirectory, "_Project");

        private static List<AsmdefInfo> EngineFreeModules()
        {
            return AsmdefCatalog.LoadProjectAsmdefs().Where(asmdef => asmdef.NoEngineReferences).ToList();
        }

        private static string ProjectDirectory(string module)
        {
            return Path.Combine(RepositoryRoot, "dotnet", module);
        }

        private static XDocument LoadProject(string module)
        {
            string path = Path.Combine(ProjectDirectory(module), module + ".csproj");
            Assert.That(File.Exists(path), Is.True, $"{module} is engine-free: add {path} and list it in the solution.");
            return XDocument.Load(path);
        }

        private static IEnumerable<string> Includes(XDocument project, string element)
        {
            return project.Descendants(element).Select(item => item.Attribute("Include").Value.Replace('\\', '/'));
        }

        [Test]
        public void Dotnet_EveryEngineFreeModule_HasAProjectCompilingItsFolder()
        {
            List<AsmdefInfo> modules = EngineFreeModules();
            Assert.That(modules, Is.Not.Empty);

            foreach (AsmdefInfo module in modules)
            {
                string asmdef = Directory.GetFiles(ModulesRoot, module.Name + ".asmdef", SearchOption.AllDirectories).Single();
                string folder = Path.GetRelativePath(ProjectDirectory(module.Name), Path.GetDirectoryName(asmdef));
                string expected = folder.Replace('\\', '/') + "/**/*.cs";

                Assert.That(Includes(LoadProject(module.Name), "Compile"), Does.Contain(expected), module.Name);
            }
        }

        [Test]
        public void Dotnet_EveryEngineFreeModule_HasTheReferencesOfItsAsmdef()
        {
            foreach (AsmdefInfo module in EngineFreeModules())
            {
                IEnumerable<string> references = Includes(LoadProject(module.Name), "ProjectReference")
                    .Select(Path.GetFileNameWithoutExtension);

                Assert.That(references, Is.EquivalentTo(module.References), module.Name);
            }
        }

        [Test]
        public void Dotnet_EverySourceFile_HasItsMetaFile()
        {
            List<string> missing = Directory.GetFiles(ModulesRoot, "*.cs", SearchOption.AllDirectories)
                .Where(file => !File.Exists(file + ".meta"))
                .Select(file => Path.GetRelativePath(RepositoryRoot, file))
                .ToList();

            Assert.That(missing, Is.Empty,
                "Open Unity so that it writes these .meta files, then commit them: " + string.Join(", ", missing));
        }
    }
}
