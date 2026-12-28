using Cybertrap.Core.Model;

namespace Cybertrap.Economy
{
    /// <summary>
    /// One look at the hosts, as the market sees them: the shares of the activity that are encrypted and
    /// unavailable, the sites with encrypted hosts, and whether the attacker still holds anything.
    /// </summary>
    internal sealed class HostSurvey
    {
        private readonly ItModel _model;
        private readonly int[] _siteSizes;
        private readonly int[] _encrypted;
        private readonly int[] _unavailable;
        private readonly double _totalWeight;

        public HostSurvey(ItModel model)
        {
            _model = model;
            _siteSizes = new int[model.Sites.Count];
            _encrypted = new int[model.Sites.Count];
            _unavailable = new int[model.Sites.Count];
            foreach (Host host in model.Hosts)
            {
                _siteSizes[host.SiteIndex]++;
            }

            foreach (Site site in model.Sites)
            {
                _totalWeight += site.ActivityWeight;
            }
        }

        public double EncryptedShare { get; private set; }

        public double UnavailableShare { get; private set; }

        /// <summary>True while a host the attacker holds is not isolated: it can still spread.</summary>
        public bool AttackerActive { get; private set; }

        /// <summary>The site of one compromised host, or <see cref="ItModel.NoSite"/> when there is none.</summary>
        public int CompromisedSite { get; private set; }

        public bool IsEncryptedAt(int site)
        {
            return _encrypted[site] > 0;
        }

        public void Look(IHostStates hosts)
        {
            System.Array.Clear(_encrypted, 0, _encrypted.Length);
            System.Array.Clear(_unavailable, 0, _unavailable.Length);
            AttackerActive = false;
            CompromisedSite = ItModel.NoSite;
            for (int i = 0; i < _model.Hosts.Count; i++)
            {
                Count(hosts, i);
            }

            EncryptedShare = Share(_encrypted);
            UnavailableShare = Share(_unavailable);
        }

        private void Count(IHostStates hosts, int index)
        {
            HostState state = hosts.StateOf(index);
            if (state == HostState.Healthy || state == HostState.Suspect)
            {
                return;
            }

            int site = _model.Hosts[index].SiteIndex;
            bool isolated = state == HostState.Isolated;

            // Cutting an encrypted host off gives nothing back: it stays encrypted.
            HostState held = isolated ? hosts.StateBeforeIsolation(index) : state;
            if (held == HostState.Encrypted)
            {
                _encrypted[site]++;
            }

            if (isolated || state == HostState.Encrypted)
            {
                _unavailable[site]++;
            }

            if (held == HostState.Infected || held == HostState.Encrypted)
            {
                AttackerActive |= !isolated;
                if (CompromisedSite == ItModel.NoSite)
                {
                    CompromisedSite = site;
                }
            }
        }

        private double Share(int[] counts)
        {
            double share = 0;
            foreach (Site site in _model.Sites)
            {
                if (_siteSizes[site.Index] > 0)
                {
                    share += site.ActivityWeight * (double)counts[site.Index] / _siteSizes[site.Index];
                }
            }

            return share / _totalWeight;
        }
    }
}
