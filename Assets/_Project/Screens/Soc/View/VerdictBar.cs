using Cybertrap.Core.Alerts;
using Cybertrap.Screens.Soc.Feed;
using Cybertrap.Screens.Soc.Labels;
using UnityEngine.UIElements;

namespace Cybertrap.Screens.Soc.View
{
    /// <summary>
    /// The true and false positive buttons for the selected alert. They send a command and show the
    /// verdict recorded: nothing here says whether it is the right one.
    /// </summary>
    internal sealed class VerdictBar
    {
        private readonly SocContext _context;
        private readonly AlertFeedView _view;
        private readonly Button _truePositive;
        private readonly Button _falsePositive;

        public VerdictBar(SocContext context, AlertFeedView view)
        {
            _context = context;
            _view = view;
            Root = SocElements.Box("soc-verdicts");
            _truePositive = NewButton(AlertVerdict.TruePositive, "soc-verdict--true");
            _falsePositive = NewButton(AlertVerdict.FalsePositive, "soc-verdict--false");
        }

        public VisualElement Root { get; }

        public void Refresh()
        {
            bool selected = _view.TryGetSelected(out var entry);
            Root.style.display = selected ? DisplayStyle.Flex : DisplayStyle.None;
            if (!selected)
            {
                return;
            }

            AlertVerdict verdict = _context.Alerts.VerdictOf(entry.Number);
            _truePositive.EnableInClassList("soc-verdict--chosen", verdict == AlertVerdict.TruePositive);
            _falsePositive.EnableInClassList("soc-verdict--chosen", verdict == AlertVerdict.FalsePositive);
        }

        private Button NewButton(AlertVerdict verdict, string className)
        {
            var button = new Button(() => Qualify(verdict)) { text = _context.Texts.Get(SocTextKeys.Verdict(verdict)) };
            button.AddToClassList("soc-verdict");
            button.AddToClassList(className);
            Root.Add(button);
            return button;
        }

        private void Qualify(AlertVerdict verdict)
        {
            if (_view.TryGetSelected(out var entry))
            {
                _context.Commands.Submit(_context.Actor, new QualifyAlertCommand(entry.Number, verdict));
            }
        }
    }
}
