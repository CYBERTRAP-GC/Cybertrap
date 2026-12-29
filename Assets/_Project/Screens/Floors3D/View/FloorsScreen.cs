using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;
using Cybertrap.UI.Kit;
using Cybertrap.UI.Shell;
using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>
    /// The floors screen (US16): one tab per site, a camera that turns by quarters and zooms down to a desk,
    /// and one selected desk at a time. It does not load anything: whoever opens it gives what it reads and
    /// the palette state. Hidden, its 3D objects are switched off and its interface stops being displayed:
    /// disabling the document would throw it away.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class FloorsScreen : MonoBehaviour, IShellScreen
    {
        [SerializeField] private UITheme _theme;

        [Tooltip("The interface kit, then the layout of this screen.")]
        [SerializeField] private StyleSheet[] _styleSheets = Array.Empty<StyleSheet>();

        [Tooltip("Parent of the camera, the light and the sites: switched off while the screen is hidden.")]
        [SerializeField] private GameObject _world;

        [SerializeField] private Camera _camera;
        [SerializeField] private IsometricRig _rig;
        [SerializeField] private SelectionView _selection;
        [SerializeField] private CrisisView _crisis;
        [SerializeField] private FloorSite[] _sites = Array.Empty<FloorSite>();

        // In the order of the IT model, which is the order of the tabs.
        private readonly List<FloorSite> _shown = new List<FloorSite>();
        private readonly List<SiteStates> _states = new List<SiteStates>();
        private readonly List<string> _siteNames = new List<string>();
        private readonly List<HostState> _worst = new List<HostState>();
        private FloorsContext _context;
        private FloorsHud _hud;
        private FloorsInput _input;
        private int _current;
        private float _crisis01;
        private bool _isShown;

        public bool CapturesKeyboard => false;

        public IsometricRig Rig => _rig;

        public FloorSite CurrentSite => _shown[_current];

        public SiteStates CurrentStates => _states[_current];

        public void Initialize(UITheme theme, StyleSheet[] styleSheets, GameObject world, Camera view,
            IsometricRig rig, SelectionView selection, CrisisView crisis, FloorSite[] sites)
        {
            _theme = theme;
            _styleSheets = styleSheets;
            _world = world;
            _camera = view;
            _rig = rig;
            _selection = selection;
            _crisis = crisis;
            _sites = sites;
        }

        public void Show(FloorsContext context, PaletteSet palette)
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            foreach (var sheet in _styleSheets)
            {
                root.styleSheets.Add(sheet);
            }

            _context = context;
            foreach (var site in context.Model.Sites)
            {
                var floor = Array.Find(_sites, candidate => candidate.SiteId == site.Id);
                if (floor == null)
                {
                    Debug.LogError($"The floors scene has no floor for the site '{site.Id}'.", this);
                    continue;
                }

                floor.gameObject.SetActive(false);
                var states = new SiteStates(floor, context.Model, context.Texts, _theme.Floors.HostState.BarMinShare);
                states.Refresh(context.Hosts);
                _shown.Add(floor);
                _states.Add(states);
                _siteNames.Add(context.Texts.Get(site.NameKey));
                _worst.Add(states.Worst);
            }

            var colors = KitColors.Of(_theme, KitPalette.From(palette));
            _hud = new FloorsHud(root, context.Texts, colors, _rig.Turn, _rig.FrameFloor);
            _input = NewInput();
            _crisis01 = palette == _theme.Crisis ? 1f : 0f;
            ShowSite(0);
        }

        /// <summary>Puts one site on display, whole, seen from the current side.</summary>
        public void ShowSite(int index)
        {
            _shown[_current].gameObject.SetActive(false);
            _current = index;
            var site = _shown[index];
            site.gameObject.SetActive(true);
            _selection.Show(site.View);
            _rig.Show(site);
            _hud.ShowTabs(_siteNames, _worst, index, ShowSite);
            _hud.ShowZones(site, ZoneTexts(site), _theme.Floors.HostState);
        }

        // The GDD has Tab go from one site to the next.
        private void StepSite(int step) => ShowSite((_current + step + _shown.Count) % _shown.Count);

        // A clicked control keeps the focus, and the same keys would move it around the banner or the floor
        // buttons while they act on the floor.
        private static void ReleaseFocus()
        {
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }

        public void OnShow(float coveredTop)
        {
            _isShown = true;
            _world.SetActive(true);
            // The ambient light belongs to the active scene: it is only this one once the screen shows.
            _crisis.Apply(_crisis01);
            _camera.rect = new Rect(0f, 0f, 1f, 1f - coveredTop);
            _hud.Show(coveredTop);
            _rig.Snap();
        }

        public void OnHide()
        {
            _isShown = false;
            _world.SetActive(false);
            _hud.Hide();
        }

        /// <summary>Brings the desks and the tab markers up to the states of the hosts.</summary>
        public void Refresh()
        {
            var isOutdated = false;
            var isSelectionOutdated = false;
            for (var i = 0; i < _states.Count; i++)
            {
                if (_states[i].Refresh(_context.Hosts))
                {
                    isOutdated |= _worst[i] != _states[i].Worst;
                    isSelectionOutdated |= i == _current;
                    _worst[i] = _states[i].Worst;
                }
            }

            if (isOutdated)
            {
                _hud.ShowTabs(_siteNames, _worst, _current, ShowSite);
            }

            // The pictogram may have appeared or gone, and the line under the name changed.
            if (isSelectionOutdated && _selection.Selected != DeskPicker.None)
            {
                _selection.Select(_selection.Selected);
            }
        }

        private List<string> ZoneTexts(FloorSite site)
        {
            var states = _states[_current];
            var texts = new List<string>();
            foreach (var zone in site.Zones)
            {
                var hosts = 0;
                for (var i = 0; i < zone.StationCount; i++)
                {
                    hosts += states.HostsOf(zone.FirstStation + i).Count;
                }

                var isServerRoom = !site.View.Desk(zone.FirstStation).HasTile;
                texts.Add(FloorsNames.Zone(_context.Texts, zone.DeskId, hosts, isServerRoom));
            }

            return texts;
        }

        private FloorsInput NewInput()
        {
            var input = new FloorsInput(position => _camera.pixelRect.Contains(position) && !_hud.Covers(position));
            input.Turned += _rig.Turn;
            input.WholeFloorAsked += _rig.FrameFloor;
            input.SelectionCleared += () => _selection.Select(DeskPicker.None);
            input.SiteStepped += StepSite;
            input.NavigationKeyUsed += ReleaseFocus;
            input.Scrolled += _rig.Scroll;
            input.Dragged += _rig.Pan;
            input.Clicked += OnClicked;
            return input;
        }

        // A first click selects a desk, a click on the selected one comes closer to it.
        private void OnClicked(Vector2 position)
        {
            var view = CurrentSite.View;
            var desk = view.Pick(_camera.ScreenPointToRay(position));
            if (desk != DeskPicker.None && desk == _selection.Selected)
            {
                _rig.FocusOn(view.Desk(desk).Anchor);
            }

            _selection.Select(desk);
        }

        private void Update()
        {
            if (!_isShown)
            {
                return;
            }

            var keyboardStep = _theme.Floors.Camera.KeyboardPanSpeed * _camera.pixelHeight * Time.unscaledDeltaTime;
            _input.Read(Mouse.current, Keyboard.current, keyboardStep);
            Refresh();
        }

        // After the rig moved the camera.
        private void LateUpdate()
        {
            if (_isShown)
            {
                _hud.Follow(_camera, CurrentSite.transform.position);
            }
        }
    }
}
