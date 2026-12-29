using System.Collections;
using System.Linq;
using Cybertrap.Screens.Floors3D;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Cybertrap.Tests.PlayMode.Floors3D
{
    /// <summary>The floors screen as the build starts it, driven by a mouse and a keyboard (US16).</summary>
    public sealed class FloorsScreenTests
    {
        private const string BootScene = "Boot";
        private const string FloorsScene = "Screen_Floors";
        private const float Timeout = 10f;
        private const float SettleSeconds = 1f;
        private const float WheelNotch = 120f;
        private const float Tolerance = 1e-2f;

        private readonly InputTestFixture _input = new InputTestFixture();
        private Keyboard _keyboard;
        private Mouse _mouse;
        private FloorsScreen _screen;
        private SelectionView _selection;
        private Camera _camera;

        [UnitySetUp]
        public IEnumerator LoadFloors()
        {
            _input.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
            yield return SceneManager.LoadSceneAsync(BootScene, LoadSceneMode.Single);
            float end = Time.realtimeSinceStartup + Timeout;
            while (SceneManager.GetActiveScene().name != FloorsScene && Time.realtimeSinceStartup < end)
            {
                yield return null;
            }

            var module = Object.FindAnyObjectByType<InputSystemUIInputModule>();
            module.UnassignActions();
            module.AssignDefaultActions();
            _screen = Object.FindAnyObjectByType<FloorsScreen>();
            _selection = Object.FindAnyObjectByType<SelectionView>();
            // Camera.main is the background camera of the boot scene.
            _camera = SceneManager.GetSceneByName(FloorsScene).GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Camera>())
                .Single();
            yield return new WaitForSecondsRealtime(SettleSeconds);
        }

        [TearDown]
        public void RestoreInput()
        {
            _input.TearDown();
        }

        [UnityTest]
        public IEnumerator SiteTab_Clicked_ShowsThatSiteWithoutSelectingADesk()
        {
            VisualElement tabs = Root().Q(className: "kit-sites");
            Assert.That(tabs.childCount, Is.EqualTo(4));

            yield return ClickAt(PanelToScreen(tabs.Children().ElementAt(1)));

            Assert.That(_screen.CurrentSite.SiteId, Is.EqualTo("london"));
            Assert.That(_screen.CurrentSite.gameObject.activeInHierarchy, Is.True);
            Assert.That(_selection.Selected, Is.EqualTo(DeskPicker.None));
        }

        [UnityTest]
        public IEnumerator Desk_ClickedTwice_IsSelectedThenZoomedTo()
        {
            Vector2 desk = _camera.WorldToScreenPoint(_screen.CurrentSite.View.Desk(0).Footprint.center);
            float whole = _camera.orthographicSize;

            yield return ClickAt(desk);

            Assert.That(_selection.Selected, Is.EqualTo(0));
            Assert.That(_camera.orthographicSize, Is.EqualTo(whole).Within(Tolerance));

            yield return ClickAt(desk);
            yield return new WaitForSecondsRealtime(SettleSeconds);

            Assert.That(_camera.orthographicSize, Is.LessThan(whole / 2f));
        }

        [UnityTest]
        public IEnumerator TurnKey_Pressed_TurnsTheViewByAQuarter()
        {
            float yaw = _camera.transform.eulerAngles.y;

            // Queued, so that the frame that follows reads it as pressed during that frame.
            _input.Press(_keyboard.eKey, queueEventOnly: true);
            yield return new WaitForSecondsRealtime(SettleSeconds);

            Assert.That(_camera.transform.eulerAngles.y, Is.EqualTo(yaw + 90f).Within(Tolerance));
        }

        [UnityTest]
        public IEnumerator TabKey_Pressed_GoesThroughTheSitesAndBackWithShift()
        {
            yield return Tap(_keyboard.tabKey);
            Assert.That(_screen.CurrentSite.SiteId, Is.EqualTo("london"));

            for (var i = 0; i < 3; i++)
            {
                yield return Tap(_keyboard.tabKey);
            }

            Assert.That(_screen.CurrentSite.SiteId, Is.EqualTo("paris"), "after the last site comes the first");

            _input.Press(_keyboard.leftShiftKey, queueEventOnly: true);
            yield return null;
            yield return Tap(_keyboard.tabKey);

            Assert.That(_screen.CurrentSite.SiteId, Is.EqualTo("istanbul"));
        }

        [UnityTest]
        public IEnumerator TabKey_AfterAClickOnAButton_LeavesNoFocusBehind()
        {
            VisualElement button = Root().Q(className: "floors-controls").Children().First();
            yield return ClickAt(PanelToScreen(button));
            Assert.That(button.focusController.focusedElement, Is.SameAs(button));

            yield return Tap(_keyboard.tabKey);

            Assert.That(button.focusController.focusedElement, Is.Null);
        }

        [UnityTest]
        public IEnumerator Wheel_OnTheFloor_ZoomsAndDragMovesTheView()
        {
            float whole = _camera.orthographicSize;

            yield return Scroll(new Vector2(_camera.pixelRect.center.x, Screen.height - 1f));
            yield return new WaitForSecondsRealtime(SettleSeconds);
            Assert.That(_camera.orthographicSize, Is.EqualTo(whole).Within(Tolerance), "the shell took the wheel");

            yield return Scroll(_camera.pixelRect.center);
            yield return new WaitForSecondsRealtime(SettleSeconds);
            Assert.That(_camera.orthographicSize, Is.LessThan(whole));

            Vector3 before = _camera.transform.position;
            yield return Drag(_camera.pixelRect.center, _camera.pixelRect.center + new Vector2(150f, 60f));

            Assert.That(_camera.transform.position, Is.Not.EqualTo(before));
            Assert.That(_selection.Selected, Is.EqualTo(DeskPicker.None), "a drag is not a click");
        }

        private IEnumerator Tap(ButtonControl key)
        {
            _input.Press(key, queueEventOnly: true);
            yield return null;
            _input.Release(key, queueEventOnly: true);
            yield return null;
            yield return null;
        }

        private IEnumerator Scroll(Vector2 position)
        {
            _input.Set(_mouse.position, position);
            _input.Set(_mouse.scroll, new Vector2(0f, WheelNotch), queueEventOnly: true);
            yield return null;
            yield return null;
        }

        private IEnumerator ClickAt(Vector2 position)
        {
            _input.Set(_mouse.position, position);
            yield return null;
            _input.Press(_mouse.leftButton, queueEventOnly: true);
            yield return null;
            _input.Release(_mouse.leftButton, queueEventOnly: true);
            yield return null;
            yield return null;
        }

        private IEnumerator Drag(Vector2 from, Vector2 to)
        {
            _input.Set(_mouse.position, from);
            yield return null;
            _input.Press(_mouse.leftButton, queueEventOnly: true);
            yield return null;
            _input.Set(_mouse.position, to);
            yield return null;
            _input.Release(_mouse.leftButton, queueEventOnly: true);
            yield return null;
        }

        private static VisualElement Root() =>
            Object.FindAnyObjectByType<FloorsScreen>().GetComponent<UIDocument>().rootVisualElement;

        private static Vector2 PanelToScreen(VisualElement element)
        {
            float scale = Screen.width / element.panel.visualTree.layout.width;
            Vector2 centre = element.worldBound.center * scale;
            return new Vector2(centre.x, Screen.height - centre.y);
        }
    }
}
