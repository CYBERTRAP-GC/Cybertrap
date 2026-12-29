using System;
using System.Collections.Generic;
using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Model
{
    /// <summary>What version 2 of the IT model file added (record 0007).</summary>
    public sealed class ItModelVersion2Tests
    {
        private const string RelativePath = "_Project/Tests/EditMode/Model/TestData/it-model.v2.test-data.json";
        private const int Workstations = 9;
        private const int DeclaredAccounts = 1;

        private static string Json()
        {
            return DataFiles.Read(RelativePath);
        }

        private static ItModelJson File()
        {
            ItModelJsonReader.TryRead(Json(), out ItModelJson file, out _);
            return file;
        }

        private static ItModel Load(string json)
        {
            ItModelLoadResult result = ItModelLoader.Load(json);
            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            return result.Model;
        }

        private static ItModel Model()
        {
            return Load(Json());
        }

        private static Host HostNamed(ItModel model, string id)
        {
            return model.Hosts[model.HostIds.IndexOf(id)];
        }

        private static void AssertError(Action<ItModelJson> change, string expected)
        {
            ItModelJson file = File();
            change(file);
            IReadOnlyList<string> errors = ItModelValidator.Validate(file);
            Assert.That(errors, Has.Some.Matches<string>(error => error.Contains(expected)), string.Join("; ", errors));
        }

        private static string Describe(Account account)
        {
            return $"{account.Index} {account.Id} {account.Kind} {account.Privilege} "
                   + $"{account.HasStrongAuthentication} {string.Join(",", account.HostIndexes)}";
        }

        [Test]
        public void Load_Version2_GivesTheSiteProfiles()
        {
            ItModel model = Model();

            Site paris = model.Sites[model.SiteIds.IndexOf("paris")];
            Site london = model.Sites[model.SiteIds.IndexOf("london")];
            Assert.That(model.HeadquartersSiteIndex, Is.EqualTo(paris.Index));
            Assert.That(paris.ActivityWeight, Is.EqualTo(60));
            Assert.That(paris.UtcOffsetHours, Is.EqualTo(1));
            Assert.That(paris.IsMarketCritical, Is.False);
            Assert.That(london.IsHeadquarters, Is.False);
            Assert.That(london.IsMarketCritical, Is.True);
        }

        [Test]
        public void Load_Version2_MarksProtectedAndItHosts()
        {
            ItModel model = Model();

            Assert.That(HostNamed(model, "PAR-DC-01").HasEdr, Is.True);
            Assert.That(HostNamed(model, "PAR-BAK-01").HasEdr, Is.False);
            Assert.That(HostNamed(model, "PAR-WS-001").IsItStaff, Is.False);
            Assert.That(HostNamed(model, "PAR-IT-001").IsItStaff, Is.True);
            Assert.That(HostNamed(model, "LON-WS-001").HasEdr, Is.False);
        }

        [Test]
        public void Load_Version2_GivesFlowsBetweenSitesWithTheirProtocols()
        {
            ItModel model = Model();

            InterSiteFlow flow = model.Network.InterSiteFlows[0];
            Assert.That(flow.FromVlan, Is.EqualTo(model.VlanIds.IndexOf("lon-users")));
            Assert.That(flow.ToVlan, Is.EqualTo(model.VlanIds.IndexOf("par-servers")));
            Assert.That(model.Network.Links[flow.LinkIndex].Id, Is.EqualTo("par-lon-vpn"));
            Assert.That(flow.Protocols, Is.EqualTo(new[] { "SMB" }));
            Assert.That(model.Network.Routes[0].Protocols, Is.EqualTo(new[] { "SMB", "HTTPS" }));
            Assert.That(model.Network.Routes[1].Protocols, Is.Empty);
        }

        [Test]
        public void Load_Version2_GivesBackups()
        {
            ItModel model = Model();

            Backup online = model.Backups[0];
            Backup tapes = model.Backups[1];
            Assert.That(online.Kind, Is.EqualTo(BackupKind.Online));
            Assert.That(model.Hosts[online.HostIndex].Id, Is.EqualTo("PAR-BAK-01"));
            Assert.That(tapes.HostIndex, Is.EqualTo(-1));
            Assert.That(tapes.CoveredHostIndexes.Count, Is.EqualTo(2));
        }

        [Test]
        public void Load_Version2_MakesOneStandardAccountPerWorkstation()
        {
            ItModel model = Model();

            List<Account> generated = model.Accounts.Skip(DeclaredAccounts).ToList();
            Assert.That(generated.Count, Is.EqualTo(Workstations));
            Assert.That(generated.Select(account => account.Id), Has.All.StartsWith("usr-"));
            Assert.That(generated.Select(account => account.Privilege), Has.All.EqualTo(AccountPrivilege.Standard));
            foreach (Account account in generated)
            {
                Host host = model.Hosts[account.HostIndexes.Single()];
                Assert.That(account.Id, Is.EqualTo("usr-" + host.Id));
                Assert.That(account.HasStrongAuthentication, Is.EqualTo(host.IsItStaff));
            }
        }

        [Test]
        public void Load_SameFileTwice_GivesTheSameAccounts()
        {
            Assert.That(Model().Accounts.Select(Describe), Is.EqualTo(Model().Accounts.Select(Describe)));
        }

        [Test]
        public void Load_Version1_MakesNoAccountAndWeighsEverySiteTheSame()
        {
            ItModel model = Load(ItModelSample.Json());

            Assert.That(model.Accounts.Count, Is.EqualTo(DeclaredAccounts));
            Assert.That(model.Sites.Select(site => site.ActivityWeight), Has.All.EqualTo(1));
            Assert.That(model.HeadquartersSiteIndex, Is.EqualTo(ItModel.NoSite));
            Assert.That(model.Backups, Is.Empty);
        }

        [Test]
        public void Validate_SampleFile_ReportsNothing()
        {
            Assert.That(ItModelValidator.Validate(File()), Is.Empty);
        }

        [Test]
        public void Validate_Version2FieldInAVersion1File_ReportsIt()
        {
            ItModelJson file = ItModelSample.Model();
            file.Hosts[0].Edr = true;

            Assert.That(ItModelValidator.Validate(file), Is.EqualTo(new[] { "hosts[0].edr: needs schemaVersion 2" }));
        }

        [Test]
        public void Validate_SiteWithoutAWeight_ReportsIt()
        {
            AssertError(file => file.Sites[0].ActivityWeight = null, "sites[0].activityWeight: is required");
        }

        [Test]
        public void Validate_WeightOfZero_ReportsIt()
        {
            AssertError(file => file.Sites[0].ActivityWeight = 0, "sites[0].activityWeight: 0 is outside");
        }

        [Test]
        public void Validate_UtcOffsetOutOfRange_ReportsIt()
        {
            AssertError(file => file.Sites[1].UtcOffsetHours = 15, "sites[1].utcOffsetHours");
        }

        [Test]
        public void Validate_NoHeadquarters_ReportsIt()
        {
            AssertError(file => file.Sites[0].Headquarters = false, "headquarters, found 0");
        }

        [Test]
        public void Validate_TwoHeadquarters_ReportsIt()
        {
            AssertError(file => file.Sites[1].Headquarters = true, "headquarters, found 2");
        }

        [Test]
        public void Validate_ProtocolListedTwice_ReportsIt()
        {
            AssertError(file => file.Routes[0].Protocols.Add("smb"), "'smb' is listed twice");
        }

        [Test]
        public void Validate_InterSiteFlowOnALanLink_ReportsIt()
        {
            AssertError(file => file.InterSiteFlows[0].Link = "par-fw-vpn", "is not a VPN link");
        }

        [Test]
        public void Validate_InterSiteFlowInsideOneSite_ReportsIt()
        {
            AssertError(file => file.InterSiteFlows[0].FromVlan = "par-users", "two different sites");
        }

        [Test]
        public void Validate_InterSiteFlowFromAVlanNoGatewayServes_ReportsIt()
        {
            AssertError(file => file.InterSiteFlows[1].FromVlan = "par-users", "no gateway attached");
        }

        [Test]
        public void Validate_OnlineBackupWithoutAServer_ReportsIt()
        {
            AssertError(file => file.Backups[0].Host = null, "is required for an online backup");
        }

        [Test]
        public void Validate_BackupOnAHostOfAnotherRole_ReportsIt()
        {
            AssertError(file => file.Backups[0].Host = "PAR-DC-01", "does not have the backup role");
        }

        [Test]
        public void Validate_BackupOfNothing_ReportsIt()
        {
            AssertError(file => file.Backups[1].Covers.Clear(), "backups[1].covers: is required");
        }

        [Test]
        public void Validate_BackupOfAnUnknownHost_ReportsIt()
        {
            AssertError(file => file.Backups[1].Covers.Add("GHOST-01"), "unknown host 'GHOST-01'");
        }

        [Test]
        public void Validate_AccountWithAGeneratedId_ReportsIt()
        {
            AssertError(file => file.Accounts[0].Id = "usr-someone", "kept for the generated accounts");
        }
    }
}
