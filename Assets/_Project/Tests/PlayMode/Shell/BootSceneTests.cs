using System.Collections;
using Cybertrap.Core.Text;
using Cybertrap.UI.Shell;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Cybertrap.Tests.PlayMode.Shell
{
    /// <summary>The boot scene as the build starts it.</summary>
    public sealed class BootSceneTests
    {
        private const string BootScene = "Boot";
        private const float ClockWait = 0.5f;

        [UnitySetUp]
        public IEnumerator LoadBoot()
        {
            yield return SceneManager.LoadSceneAsync(BootScene, LoadSceneMode.Single);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Boot_Started_ShowsTheBannerWithoutMissingText()
        {
            VisualElement root = Root();

            root.Query<Label>().ForEach(label =>
                Assert.That(label.text, Does.Not.Contain(TextConstants.MissingKeyOpen), label.text));
            Assert.That(root.Q<Label>(TopBanner.PriceName), Is.Not.Null);
            yield break;
        }

        [UnityTest]
        public IEnumerator Boot_Running_MovesTheCrisisClock()
        {
            Label time = Root().Q<Label>(TopBanner.TimeName);
            string start = time.text;

            yield return new WaitForSecondsRealtime(ClockWait);

            Assert.That(time.text, Is.Not.EqualTo(start));
        }

        [UnityTest]
        public IEnumerator PauseButton_Submitted_FreezesTheCrisisClock()
        {
            VisualElement root = Root();
            var button = root.Q<Button>(TopBanner.PauseName);
            using (NavigationSubmitEvent submit = NavigationSubmitEvent.GetPooled())
            {
                submit.target = button;
                button.SendEvent(submit);
            }

            yield return null;
            yield return null;
            Label time = root.Q<Label>(TopBanner.TimeName);
            string paused = time.text;
            yield return new WaitForSecondsRealtime(ClockWait);

            Assert.That(time.text, Is.EqualTo(paused));
        }

        private static VisualElement Root()
        {
            var shell = Object.FindAnyObjectByType<ShellView>();
            return shell.GetComponent<UIDocument>().rootVisualElement;
        }
    }
}
