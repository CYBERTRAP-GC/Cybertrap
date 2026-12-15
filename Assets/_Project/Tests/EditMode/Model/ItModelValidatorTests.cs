using System;
using System.Collections.Generic;
using Cybertrap.Content.Schema;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Model
{
    public sealed class ItModelValidatorTests
    {
        private static IReadOnlyList<string> ErrorsAfter(Action<ItModelJson> change)
        {
            ItModelJson model = ItModelSample.Model();
            change(model);
            return ItModelValidator.Validate(model);
        }

        private static void AssertError(IReadOnlyList<string> errors, string expected)
        {
            Assert.That(errors, Has.Some.Matches<string>(error => error.Contains(expected)), string.Join("; ", errors));
        }

        [Test]
        public void Validate_SampleFile_ReportsNothing()
        {
            Assert.That(ItModelValidator.Validate(ItModelSample.Model()), Is.Empty);
        }

        [Test]
        public void Validate_OtherSchemaVersion_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.SchemaVersion = 2), "schemaVersion");
        }

        [Test]
        public void Validate_DuplicateSiteId_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Sites[1].Id = "paris"), "duplicate id 'paris'");
        }

        [Test]
        public void Validate_MissingId_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Vlans[0].Id = null), "vlans[0].id: is required");
        }

        [Test]
        public void Validate_VlanInUnknownSite_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Vlans[0].Site = "rome"), "unknown site 'rome'");
        }

        [Test]
        public void Validate_VlanTagOutOfRange_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Vlans[0].Tag = 0), "vlans[0].tag");
        }

        [Test]
        public void Validate_SameVlanTagTwiceInOneSite_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Vlans[1].Tag = 10), "already used");
        }

        [Test]
        public void Validate_BadSubnet_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Vlans[0].Subnet = "10.1.10.0/33"), "vlans[0].subnet");
        }

        [Test]
        public void Validate_MissingKind_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Devices[0].Kind = null), "devices[0].kind: is required");
        }

        [Test]
        public void Validate_DeviceAttachedToAVlanOfAnotherSite_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Devices[0].Vlans.Add("lon-users")), "is not in site 'paris'");
        }

        [Test]
        public void Validate_VpnLinkInsideOneSite_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Links[1].To = "par-fw"), "different sites");
        }

        [Test]
        public void Validate_VpnLinkBetweenNonGateways_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Devices[1].Kind = Cybertrap.Core.Model.DeviceKind.Router),
                "two VPN gateways");
        }

        [Test]
        public void Validate_RouteThroughADeviceNotAttached_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Routes[0].Via = "par-vpn"), "is not attached");
        }

        [Test]
        public void Validate_HostInAVlanOfAnotherSite_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Hosts[0].Vlan = "lon-users"), "is not in site 'paris'");
        }

        [Test]
        public void Validate_GroupWithoutHosts_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.HostGroups[0].Count = 0), "count must be at least 1");
        }

        [Test]
        public void Validate_GroupWithBadPattern_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.HostGroups[0].NamePattern = "PAR-WS-{"), "namePattern");
        }

        [Test]
        public void Validate_GroupNamesWithoutANumber_ReportsADuplicate()
        {
            AssertError(ErrorsAfter(model => model.HostGroups[0].NamePattern = "PAR-WS"), "duplicate host name");
        }

        [Test]
        public void Validate_HostNamedLikeAGroupHost_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Hosts[0].Id = "PAR-WS-001"), "duplicate id 'PAR-WS-001'");
        }

        [Test]
        public void Validate_ReachFromUnknownVlan_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Hosts[0].ReachFromVlans.Add("nowhere")), "unknown VLAN 'nowhere'");
        }

        [Test]
        public void Validate_AccountOnUnknownHost_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Accounts[0].Hosts.Add("GHOST-01")), "unknown host 'GHOST-01'");
        }

        [Test]
        public void Validate_SiteWithoutVlan_ReportsIt()
        {
            AssertError(ErrorsAfter(model => model.Sites.Add(new ItModelJson.SiteJson { Id = "rome", NameKey = "site.rome" })),
                "site 'rome' has no VLAN");
        }

        [Test]
        public void Validate_SeveralProblems_ReportsAllOfThem()
        {
            var errors = ErrorsAfter(model =>
            {
                model.SchemaVersion = 2;
                model.Vlans[0].Tag = 0;
            });

            Assert.That(errors, Has.Count.EqualTo(2));
        }
    }
}
