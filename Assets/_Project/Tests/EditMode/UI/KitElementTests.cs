using System;
using System.IO;
using System.Text.RegularExpressions;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Model;
using Cybertrap.UI.Kit;
using Cybertrap.UI.Theme;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.UIElements;

namespace Cybertrap.Tests.EditMode.UI
{
    public sealed class KitElementTests
    {
        private const string ThemePath = "Assets/_Project/UI/Theme/UITheme.asset";
        private const string SheetPath = "Assets/_Project/UI/Theme/Kit.uss";

        private UITheme _theme;
        private KitColors _day;

        [SetUp]
        public void LoadTheme()
        {
            _theme = AssetDatabase.LoadAssetAtPath<UITheme>(ThemePath);
            _day = KitColors.Of(_theme, KitPalette.From(_theme.Day));
        }

        [Test]
        public void EveryIconTheKitAsksForHasARuleAndAFile()
        {
            string sheet = File.ReadAllText(SheetPath);
            var ids = new System.Collections.Generic.List<string> { KitIconId.Lock, KitIconId.Pause,
                KitIconId.Notification };
            foreach (HostState state in KitClass.States)
            {
                ids.Add(KitIconId.State(state));
            }

            foreach (AlertSeverity severity in Enum.GetValues(typeof(AlertSeverity)))
            {
                ids.Add(KitIconId.Severity(severity));
            }

            foreach (string id in ids)
            {
                Match rule = Regex.Match(sheet, @"\." + KitClass.IconOf(id) + @" \{[^}]*url\(""([^""]+)""\)");
                Assert.IsTrue(rule.Success, "No icon rule for " + id);
                string file = rule.Groups[1].Value.TrimStart('/');
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<VectorImage>(file), file);
            }
        }

        [Test]
        public void SelectedRowTakesTheAccentBar()
        {
            VisualElement row = Kit.Row("a", "b", "c");
            row.AddToClassList(KitClass.Selected);

            KitPaint.Apply(row, _day);

            Assert.AreEqual(_day.Palette.AccentText, row.style.borderLeftColor.value);
        }

        [Test]
        public void DangerKeepsItsRedByDay()
        {
            Button button = KitControls.Button("a", KitButtonKind.Danger, null);

            KitPaint.Apply(button, _day);

            Assert.AreEqual(_theme.Crisis.AccentFill, button.style.backgroundColor.value);
        }

        [Test]
        public void HoverOnDangerDarkensUnderItsLightText()
        {
            Button button = KitControls.Button("a", KitButtonKind.Danger, null);

            KitPaint.Apply(button, _day);

            VisualElement wash = button.Q(className: KitClass.Wash);
            Assert.AreEqual(_day.Palette.Night.r, wash.style.backgroundColor.value.r);
        }

        [Test]
        public void SeverityTagLeavesItsIconToTheStyleSheet()
        {
            VisualElement tag = KitMarkers.Severity(AlertSeverity.High, "a");

            KitPaint.Apply(tag, _day);

            VisualElement icon = tag.Q(className: KitClass.Icon);
            Assert.AreEqual(StyleKeyword.Null, icon.style.unityBackgroundImageTintColor.keyword);
        }

        [Test]
        public void ToastIconSitsInItsSeverityTint()
        {
            Button toast = KitNotification.Toast("a", "b", KitIconId.Notification,
                KitClass.Severity(AlertSeverity.High), null);

            KitPaint.Apply(toast, _day);

            VisualElement icon = toast.Q(className: KitClass.Icon);
            Assert.IsTrue(icon.parent.ClassListContains(KitClass.Severity(AlertSeverity.High)));
            Assert.AreEqual(StyleKeyword.Null, icon.style.unityBackgroundImageTintColor.keyword);
        }

        [Test]
        public void MoodFillsAsManyNotchesAsItsLevel()
        {
            VisualElement mood = KitGauges.Mood(2, "a");

            Assert.AreEqual(2, mood.Query(className: KitClass.Selected).ToList().Count);
            Assert.AreEqual(0, mood.Query(className: KitClass.NotchHigh).ToList().Count);
        }

        [Test]
        public void SplitDrawsNoPartForAnEmptyState()
        {
            var names = new[] { "a", "b", "c", "d", "e" };

            VisualElement split = KitGauges.Split(new[] { 4, 0, 1, 0, 0 }, names);

            Assert.AreEqual(2, split.Query(className: "kit-split__part").ToList().Count);
            Assert.AreEqual(names.Length, split.Query(className: "kit-split__entry").ToList().Count);
        }

        [Test]
        public void HealthySiteHasNoMarker()
        {
            VisualElement tabs = KitTabs.Sites(new[] { "a", "b" },
                new[] { HostState.Healthy, HostState.Infected }, 0, null);

            Assert.IsNull(tabs[0].Q(className: "kit-picto"));
            Assert.IsNotNull(tabs[1].Q(className: "kit-picto"));
        }

        [Test]
        public void SwitchShowsItsState()
        {
            var toggle = new KitSwitch(false, null);

            toggle.Show(true);

            Assert.IsTrue(toggle.IsOn);
            Assert.IsTrue(toggle.ClassListContains(KitClass.Selected));
        }
    }
}
