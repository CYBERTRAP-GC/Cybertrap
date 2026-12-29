using System;
using System.Collections.Generic;
using System.Linq;
using Cybertrap.Core.Model;

namespace Cybertrap.Content.Schema
{
    // What version 2 added (record 0007): checked in a version 2 file, refused in a version 1 file.
    public sealed partial class ItModelValidator
    {
        private readonly IdIndex _backups = new IdIndex();

        private void CheckVersionRules()
        {
            if (_model.SchemaVersion == ItModelConstants.FirstSchemaVersion)
            {
                CheckNoVersion2Fields();
            }
            else if (_model.SchemaVersion == ItModelConstants.LatestSchemaVersion)
            {
                CheckSiteProfiles();
                CheckRouteProtocols();
                CheckInterSiteFlows();
                CheckBackups();
                CheckReservedAccountIds();
            }
        }

        private void CheckSiteProfiles()
        {
            int headquarters = 0;
            for (int i = 0; i < _model.Sites.Count; i++)
            {
                ItModelJson.SiteJson site = _model.Sites[i];
                string path = At("sites", i);
                RequireInRange(
                    path + ".activityWeight", site.ActivityWeight, ItModelConstants.MinActivityWeight, int.MaxValue);
                RequireInRange(
                    path + ".utcOffsetHours", site.UtcOffsetHours, ItModelConstants.MinUtcOffsetHours,
                    ItModelConstants.MaxUtcOffsetHours);
                if (site.Headquarters == true)
                {
                    headquarters++;
                }
            }

            if (headquarters != 1)
            {
                Add("sites", $"exactly one site must be the headquarters, found {headquarters}");
            }
        }

        private void CheckRouteProtocols()
        {
            for (int i = 0; i < _model.Routes.Count; i++)
            {
                CheckProtocols(At("routes", i) + ".protocols", _model.Routes[i].Protocols);
            }
        }

        private void CheckProtocols(string path, List<string> protocols)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < protocols.Count; i++)
            {
                RequireText(At(path, i), protocols[i]);
                if (!seen.Add(protocols[i] ?? string.Empty))
                {
                    Add(At(path, i), $"'{protocols[i]}' is listed twice");
                }
            }
        }

        private void CheckInterSiteFlows()
        {
            for (int i = 0; i < _model.InterSiteFlows.Count; i++)
            {
                ItModelJson.InterSiteFlowJson flow = _model.InterSiteFlows[i];
                string path = At("interSiteFlows", i);
                int from = Resolve(_vlans, path + ".fromVlan", flow.FromVlan, "VLAN");
                int to = Resolve(_vlans, path + ".toVlan", flow.ToVlan, "VLAN");
                int link = Resolve(_links, path + ".link", flow.Link, "link");
                CheckProtocols(path + ".protocols", flow.Protocols);
                if (from >= 0 && to >= 0 && link >= 0)
                {
                    CheckFlowPath(path, _model.Links.First(candidate => candidate.Id == flow.Link), from, to);
                }
            }
        }

        private void CheckFlowPath(string path, ItModelJson.LinkJson link, int from, int to)
        {
            if (link.Kind != LinkKind.Vpn)
            {
                Add(path + ".link", $"'{link.Id}' is not a VPN link");
            }
            else if (_vlanSite[from] == _vlanSite[to])
            {
                Add(path, "fromVlan and toVlan must be in two different sites");
            }
            else
            {
                CheckLinkServes(path + ".fromVlan", link, from);
                CheckLinkServes(path + ".toVlan", link, to);
            }
        }

        // A gateway only serves VLANs of its own site, so this also checks that the link goes to that site.
        private void CheckLinkServes(string path, ItModelJson.LinkJson link, int vlan)
        {
            if (!IsAttached(link.From, vlan) && !IsAttached(link.To, vlan))
            {
                Add(path, $"link '{link.Id}' has no gateway attached to VLAN '{_vlans.IdAt(vlan)}'");
            }
        }

        private bool IsAttached(string deviceId, int vlan)
        {
            return deviceId != null && _devices.TryGetIndex(deviceId, out int device)
                                    && _deviceVlans[device].Contains(vlan);
        }

        private void CheckBackups()
        {
            for (int i = 0; i < _model.Backups.Count; i++)
            {
                ItModelJson.BackupJson backup = _model.Backups[i];
                string path = At("backups", i);
                Register(_backups, path, backup.Id);
                RequireValue(path + ".kind", backup.Kind.HasValue);
                CheckBackupServer(path, backup);
                CheckCoveredHosts(path, backup);
            }
        }

        // An online backup can be encrypted with its server, so it has to say which one that is.
        private void CheckBackupServer(string path, ItModelJson.BackupJson backup)
        {
            if (string.IsNullOrWhiteSpace(backup.Host))
            {
                if (backup.Kind == BackupKind.Online)
                {
                    Add(path + ".host", "is required for an online backup");
                }

                return;
            }

            ItModelJson.HostJson server = _model.Hosts.Find(host => host.Id == backup.Host);
            if (server == null)
            {
                Add(path + ".host", $"unknown listed host '{backup.Host}'");
            }
            else if (server.Role != HostRole.Backup)
            {
                Add(path + ".host", $"host '{backup.Host}' does not have the backup role");
            }
        }

        private void CheckCoveredHosts(string path, ItModelJson.BackupJson backup)
        {
            if (backup.Covers.Count == 0)
            {
                Add(path + ".covers", "is required");
            }

            var seen = new HashSet<int>();
            for (int i = 0; i < backup.Covers.Count; i++)
            {
                string coveredPath = At(path + ".covers", i);
                int host = Resolve(_hosts, coveredPath, backup.Covers[i], "host");
                if (host >= 0 && !seen.Add(host))
                {
                    Add(coveredPath, $"host '{backup.Covers[i]}' is listed twice");
                }
            }
        }

        private void CheckReservedAccountIds()
        {
            for (int i = 0; i < _model.Accounts.Count; i++)
            {
                string id = _model.Accounts[i].Id;
                if (id != null && id.StartsWith(ItModelConstants.GeneratedAccountIdPrefix, StringComparison.Ordinal))
                {
                    Add(At("accounts", i) + ".id",
                        $"ids starting with '{ItModelConstants.GeneratedAccountIdPrefix}' are kept for the "
                        + "generated accounts");
                }
            }
        }

        private void CheckNoVersion2Fields()
        {
            for (int i = 0; i < _model.Sites.Count; i++)
            {
                ItModelJson.SiteJson site = _model.Sites[i];
                RejectIf(
                    site.ActivityWeight.HasValue || site.UtcOffsetHours.HasValue || site.Headquarters.HasValue
                    || site.MarketCritical.HasValue,
                    At("sites", i));
            }

            for (int i = 0; i < _model.HostGroups.Count; i++)
            {
                ItModelJson.HostGroupJson group = _model.HostGroups[i];
                RejectIf(
                    group.Edr.HasValue || group.ItStaff.HasValue || group.StrongAuthentication.HasValue,
                    At("hostGroups", i));
            }

            for (int i = 0; i < _model.Hosts.Count; i++)
            {
                RejectIf(_model.Hosts[i].Edr.HasValue, At("hosts", i) + ".edr");
            }

            for (int i = 0; i < _model.Routes.Count; i++)
            {
                RejectIf(_model.Routes[i].Protocols.Count > 0, At("routes", i) + ".protocols");
            }

            for (int i = 0; i < _model.Accounts.Count; i++)
            {
                RejectIf(
                    _model.Accounts[i].StrongAuthentication.HasValue, At("accounts", i) + ".strongAuthentication");
            }

            RejectIf(_model.InterSiteFlows.Count > 0, "interSiteFlows");
            RejectIf(_model.Backups.Count > 0, "backups");
        }

        private void RejectIf(bool present, string path)
        {
            if (present)
            {
                Add(path, $"needs schemaVersion {ItModelConstants.LatestSchemaVersion}");
            }
        }

        private void RequireInRange(string path, int? value, int min, int max)
        {
            if (!value.HasValue)
            {
                Add(path, "is required");
            }
            else if (value.Value < min || value.Value > max)
            {
                Add(path, $"{value.Value} is outside {min} to {max}");
            }
        }
    }
}
