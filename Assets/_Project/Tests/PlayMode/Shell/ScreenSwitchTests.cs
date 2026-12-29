using System.Collections;
using System.Linq;
using Cybertrap.UI.Shell;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Cybertrap.Tests.PlayMode.Shell
{
    /// <summary>Switching screens from the boot scene, with the bar and with the number keys.</summary>
    public sealed class ScreenSwitchTests
    {
        private const string BootScene = "Boot";
        private const string FloorsScene = "Screen_Floors";
        private const string NetworkScene = "Screen_Network";
        private const string SocScene = "Screen_Soc";
        private const float LoadTimeout = 10f;
        private const float WheelNotch = 120f;

        // Frames for a panel to lay out what was just added to it.
        private const int LayoutFrames = 3;

        // Gives the test its own input devices, read even when the editor has no focus (batch mode).
        private readonly InputTestFixture _input = new InputTestFixture();
        private Keyboard _keyboard;
        private Mouse _mouse;

        [UnitySetUp]
        public IEnumerator LoadBoot()
        {
            _input.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
            yield return SceneManager.LoadSceneAsync(BootScene, LoadSceneMode.Single);
            yield return WaitForActive(FloorsScene);
            RestartUiInput();
        }

        [TearDown]
        public void RestoreInput()
        {
            _input.TearDown();
        }

        [UnityTest]
        public IEnumerator Boot_Started_ShowsTheFirstScreenUnderTheShell()
        {
            yield return null;

            Camera floor = CameraOf(FloorsScene);
            Assert.That(floor.rect.height, Is.InRange(0.5f, 0.99f), "the camera must leave room for the shell");
            Assert.That(Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(l => l.enabled), Is.EqualTo(1));
            Assert.That(Tab("floors").ClassListContains(ScreenBar.ActiveClass), Is.True);
            Assert.That(Tab("crisis_cell").ClassListContains(ScreenBar.LockedClass), Is.True);
        }

        [UnityTest]
        public IEnumerator Tab_Chosen_ShowsItsSceneAndKeepsThePreviousOne()
        {
            Click(Tab("network"));
            yield return WaitForActive(NetworkScene);
            yield return null;

            Scene floors = SceneManager.GetSceneByName(FloorsScene);
            Assert.That(floors.isLoaded, Is.True, "a screen stays loaded once visited");
            Assert.That(ActiveCamerasOf(floors), Is.Empty, "a hidden screen draws nothing");
            Assert.That(Tab("network").ClassListContains(ScreenBar.ActiveClass), Is.True);

            Click(Tab("floors"));
            yield return null;

            Assert.That(ActiveCamerasOf(floors), Is.Not.Empty);
            Scene network = SceneManager.GetSceneByName(NetworkScene);
            Assert.That(network.GetRootGameObjects().Any(root => root.activeSelf), Is.False);
        }

        [UnityTest]
        public IEnumerator Network_Shown_DrawsTheMapUnderTheShell()
        {
            Click(Tab("network"));
            yield return WaitForActive(NetworkScene);
            yield return null;

            Scene network = SceneManager.GetSceneByName(NetworkScene);
            Assert.That(network.GetRootGameObjects().Single().transform.Find("NetworkMapLayout"), Is.Not.Null);
            Assert.That(CameraOf(NetworkScene).rect.height, Is.InRange(0.5f, 0.99f));
            Assert.That(Label(ShellMessages.NoteName).style.display.value, Is.EqualTo(DisplayStyle.None));
        }

        [UnityTest]
        public IEnumerator Network_WheelOverTheShell_DoesNotZoomTheMap()
        {
            Click(Tab("network"));
            yield return WaitForActive(NetworkScene);
            yield return null;
            Camera map = CameraOf(NetworkScene);
            float fitted = map.orthographicSize;

            yield return Scroll(new Vector2(map.pixelRect.center.x, Screen.height - 1f));

            Assert.That(map.orthographicSize, Is.EqualTo(fitted), "the banner took the wheel");

            yield return Scroll(map.pixelRect.center);

            Assert.That(map.orthographicSize, Is.LessThan(fitted), "the map takes its own wheel");
        }

        [UnityTest]
        public IEnumerator Soc_AlertClicked_OpensTheHostSheet()
        {
            Click(Tab("soc"));
            yield return WaitForActive(SocScene);
            VisualElement soc = SocScreenRoot();
            yield return WaitFor(soc, "alert-row");
            // A new alert would rebuild the list between the press and the release.
            Click(Root().Q<Button>("banner-pause"));
            for (int frame = 0; frame < LayoutFrames; frame++)
            {
                yield return null;
            }

            yield return ClickAt(soc.Q(className: "alert-row"));

            yield return WaitFor(soc, "soc-sheet__name");
        }

        [UnityTest]
        public IEnumerator Soc_Shown_FillsTheRoomLeftAndTakesThePointer()
        {
            Click(Tab("soc"));
            yield return WaitForActive(SocScene);
            yield return null;
            yield return null;

            VisualElement soc = SocScreenRoot();
            float window = soc.panel.visualTree.layout.height;
            float covered = Object.FindAnyObjectByType<ShellView>().CoveredTop * window;
            Assert.That(soc.worldBound.yMin, Is.EqualTo(covered).Within(1f));
            Assert.That(soc.worldBound.yMax, Is.EqualTo(window).Within(1f));
            Assert.That(Root().panel.Pick(soc.worldBound.center), Is.Null, "the shell must let the pointer through");
            Assert.That(soc.panel.Pick(soc.worldBound.center), Is.Not.Null);

            Click(Tab("floors"));
            yield return null;

            Assert.That(soc.style.display.value, Is.EqualTo(DisplayStyle.None));
        }

        [UnityTest]
        public IEnumerator Tab_LockedScreen_SaysSoAndStays()
        {
            Click(Tab("crisis_cell"));
            yield return null;
            yield return null;

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(FloorsScene));
            Assert.That(Label(ShellMessages.NoticeName).style.display.value, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(Label(ShellMessages.NoticeName).text, Is.Not.Empty);
        }

        [UnityTest]
        public IEnumerator NumberKey_Pressed_SwitchesScreen()
        {
            _input.Press(_keyboard.digit3Key);

            yield return WaitForActive(SocScene);
        }

        // The UI actions are a shared asset: once a test has used them, they stay tied to its devices.
        private static void RestartUiInput()
        {
            var module = Object.FindAnyObjectByType<InputSystemUIInputModule>();
            module.UnassignActions();
            module.AssignDefaultActions();
        }

        // The wheel is read by the frame that follows, so the event is only queued here.
        private IEnumerator Scroll(Vector2 position)
        {
            _input.Set(_mouse.position, position);
            _input.Set(_mouse.scroll, new Vector2(0f, WheelNotch), queueEventOnly: true);
            yield return null;
            yield return null;
        }

        // A real click: through the input system and the event system of the boot scene.
        private IEnumerator ClickAt(VisualElement element)
        {
            float scale = Screen.width / element.panel.visualTree.layout.width;
            Vector2 centre = element.worldBound.center * scale;
            _input.Set(_mouse.position, new Vector2(centre.x, Screen.height - centre.y));
            yield return null;
            _input.Press(_mouse.leftButton);
            yield return null;
            _input.Release(_mouse.leftButton);
            yield return null;
        }

        private static IEnumerator WaitFor(VisualElement root, string className)
        {
            float end = Time.realtimeSinceStartup + LoadTimeout;
            while (root.Q(className: className) == null && Time.realtimeSinceStartup < end)
            {
                yield return null;
            }

            Assert.That(root.Q(className: className), Is.Not.Null, className);
        }

        private static VisualElement SocScreenRoot()
        {
            return Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None)
                .Select(document => document.rootVisualElement.Q(className: "soc-screen"))
                .Single(screen => screen != null);
        }

        private static IEnumerator WaitForActive(string scene)
        {
            float end = Time.realtimeSinceStartup + LoadTimeout;
            while (SceneManager.GetActiveScene().name != scene && Time.realtimeSinceStartup < end)
            {
                yield return null;
            }

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(scene));
        }

        private static Camera CameraOf(string scene)
        {
            return ActiveCamerasOf(SceneManager.GetSceneByName(scene)).Single();
        }

        private static Camera[] ActiveCamerasOf(Scene scene)
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Camera>(true))
                .Where(camera => camera.isActiveAndEnabled)
                .ToArray();
        }

        private static VisualElement Root()
        {
            var shell = Object.FindAnyObjectByType<ShellView>();
            return shell.GetComponent<UIDocument>().rootVisualElement;
        }

        private static Button Tab(string id)
        {
            return Root().Q<Button>(ScreenBar.TabNamePrefix + id);
        }

        private static Label Label(string name)
        {
            return Root().Q<Label>(name);
        }

        private static void Click(Button button)
        {
            using (NavigationSubmitEvent submit = NavigationSubmitEvent.GetPooled())
            {
                submit.target = button;
                button.SendEvent(submit);
            }
        }
    }
}
