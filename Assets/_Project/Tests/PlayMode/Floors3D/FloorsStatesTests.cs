using System.Collections;
using System.IO;
using Cybertrap.Content.Schema;
using Cybertrap.Content.Text;
using Cybertrap.Core.Model;
using Cybertrap.Screens.Floors3D;
using Cybertrap.UI.Theme;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Cybertrap.Tests.PlayMode.Floors3D
{
    /// <summary>A host that changes state reaches the running floors screen (US17).</summary>
    public sealed class FloorsStatesTests
    {
        private const string FloorsScene = "Screen_Floors";
        private const string ModelPath = "_Project/Data/Scenario/it-model.json";
        private const string TextPath = "_Project/Data/Localization/texts.csv";

        private ItModel _model;
        private ChangingHosts _hosts;
        private FloorsScreen _screen;

        [UnitySetUp]
        public IEnumerator OpenFloors()
        {
            yield return SceneManager.LoadSceneAsync(FloorsScene, LoadSceneMode.Single);
            _model = ItModelLoader.Load(Read(ModelPath)).Model;
            _hosts = new ChangingHosts(_model.Hosts.Count);
            _screen = Object.FindAnyObjectByType<FloorsScreen>();
            var context = new FloorsContext
            {
                Model = _model,
                Texts = TextTableCsvReader.Read(Read(TextPath), TextFileConstants.DefaultLanguage).Table,
                Hosts = _hosts,
            };
            // Any palette does: this test is about the states.
            _screen.Show(context, new PaletteSet());
            _screen.OnShow(0f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Host_Encrypted_ShowsOnItsDeskAndOnTheSiteTab()
        {
            VisualElement paris = Tabs().ElementAt(0);
            Assert.That(paris.Q(className: "kit-picto"), Is.Null);
            var desk = _screen.CurrentSite.View.Desk(0);

            foreach (var host in _screen.CurrentStates.HostsOf(0))
            {
                _hosts.Set(host, HostState.Encrypted);
            }

            yield return null;
            yield return null;

            Assert.That(desk.State, Is.EqualTo(HostState.Encrypted));
            Assert.That(desk.BadgeShown, Is.True);
            Assert.That(Tabs().ElementAt(0).Q(className: "kit-picto"), Is.Not.Null);
        }

        private VisualElement Tabs() =>
            _screen.GetComponent<UIDocument>().rootVisualElement.Q(className: "kit-sites");

        private static string Read(string path) => File.ReadAllText(Path.Combine(Application.dataPath, path));

        private sealed class ChangingHosts : IHostStates
        {
            private readonly HostState[] _states;

            public ChangingHosts(int count)
            {
                _states = new HostState[count];
            }

            public int Count => _states.Length;

            public HostState StateOf(int hostIndex) => _states[hostIndex];

            public HostState StateBeforeIsolation(int hostIndex) => HostState.Healthy;

            public void Set(int hostIndex, HostState state) => _states[hostIndex] = state;
        }
    }
}
