using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using Cybertrap.Screens.Soc.Feed;
using Cybertrap.Screens.Soc.Labels;
using Cybertrap.UI.Theme;
using UnityEngine.UIElements;

namespace Cybertrap.Screens.Soc.View
{
    /// <summary>
    /// The right column of mock-up 19, reduced to what the game already knows about the host of the
    /// selected alert. The full host sheet (accounts, processes) is T068.
    /// </summary>
    internal sealed class HostSheetPanel
    {
        private readonly SocContext _context;
        private readonly AlertFeedView _view;
        private readonly PaletteSet _palette;
        private readonly VisualElement _body;

        public HostSheetPanel(SocContext context, AlertFeedView view, PaletteSet palette)
        {
            _context = context;
            _view = view;
            _palette = palette;
            Root = SocElements.Panel(context.Texts.Get(SocTextKeys.SheetTitle), "soc-sheet", palette);
            _body = SocElements.Box("soc-sheet__body");
            Root.Add(_body);
        }

        public VisualElement Root { get; }

        public void Refresh()
        {
            _body.Clear();
            if (!_view.TryGetSelected(out var entry))
            {
                AddNote(SocTextKeys.SheetEmpty);
            }
            else if (entry.HostIndex == AlertRaised.NoHost)
            {
                AddNote(SocTextKeys.SheetNoHost);
            }
            else
            {
                AddHost(_context.Model.Hosts[entry.HostIndex]);
            }
        }

        private void AddNote(string textKey)
        {
            Label note = SocElements.Text(_context.Texts.Get(textKey), "soc-note");
            note.style.color = _palette.Text;
            _body.Add(note);
        }

        private void AddHost(Host host)
        {
            Label name = SocElements.Text(host.Id, "soc-sheet__name");
            name.style.color = _palette.Text;
            _body.Add(name);

            Vlan vlan = _context.Model.Vlans[host.VlanIndex];
            AddRow(SocTextKeys.SheetSite, _context.Texts.Get(_context.Model.Sites[host.SiteIndex].NameKey));
            AddRow(SocTextKeys.SheetVlan, vlan.Tag.ToString());
            AddRow(SocTextKeys.SheetSubnet, vlan.Subnet);
            AddRow(SocTextKeys.SheetRole, _context.Texts.Get(SocTextKeys.Role(host.Role)));
            AddRow(SocTextKeys.SheetState, _context.Texts.Get(SocTextKeys.State(_context.Hosts.StateOf(host.Index))));
        }

        private void AddRow(string labelKey, string value)
        {
            VisualElement row = SocElements.Box("soc-sheet__row");
            Label label = SocElements.Text(_context.Texts.Get(labelKey), "soc-sheet__label");
            Label content = SocElements.Text(value, "soc-sheet__value");
            label.style.color = _palette.Text;
            content.style.color = _palette.Text;
            row.Add(label);
            row.Add(content);
            _body.Add(row);
        }
    }
}
