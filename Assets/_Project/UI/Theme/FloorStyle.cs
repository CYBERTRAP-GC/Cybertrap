using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>How the 3D floors show the host states, the selected desk and the crisis light.</summary>
    [Serializable]
    public sealed class FloorStyle
    {
        [SerializeField] private HostStateStyle _hostState = new HostStateStyle();
        [SerializeField] private SelectionStyle _selection = new SelectionStyle();
        [SerializeField] private FloorCameraStyle _camera = new FloorCameraStyle();

        [Header("Day and crisis light (Crisis01 = 0 and 1)")]
        [SerializeField] private SceneLightStyle _dayLight =
            new SceneLightStyle(Color.white, 0.707f, new Color(0.735f, 0.735f, 0.735f));

        [SerializeField] private SceneLightStyle _crisisLight =
            new SceneLightStyle(new Color32(0xBC, 0x93, 0x99, 0xFF), 0.707f, new Color32(0x89, 0x6A, 0x6F, 0xFF));

        [SerializeField] private float _crisisDurationSeconds = 1.5f;

        public HostStateStyle HostState => _hostState;

        public SelectionStyle Selection => _selection;

        public FloorCameraStyle Camera => _camera;

        public SceneLightStyle DayLight => _dayLight;

        public SceneLightStyle CrisisLight => _crisisLight;

        public float CrisisDurationSeconds => _crisisDurationSeconds;
    }
}
