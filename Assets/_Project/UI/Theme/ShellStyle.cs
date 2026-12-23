using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>Settings of the interface around the screens that a style sheet cannot hold.</summary>
    [Serializable]
    public sealed class ShellStyle
    {
        [Tooltip("How long a notice stays on screen, in real seconds.")]
        [SerializeField] private float _noticeSeconds = 3f;

        public float NoticeSeconds => _noticeSeconds;
    }
}
