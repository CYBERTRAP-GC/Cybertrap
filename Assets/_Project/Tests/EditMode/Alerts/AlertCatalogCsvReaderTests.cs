using Cybertrap.Content.Alerts;
using Cybertrap.Core.Alerts;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Alerts
{
    public sealed class AlertCatalogCsvReaderTests
    {
        private const string Header = "id;texte;source;gravite;vrai_faux;acte\n";

        [Test]
        public void Read_CyberExport_WithByteOrderMarkAndExtraColumns_GivesTheAlerts()
        {
            AlertLoadResult<AlertCatalog> result = AlertCatalogCsvReader.Read(
                "﻿" + Header + "AL1;\"Trafic; sortant\";Pare-feu;high;true;2\n");

            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            AlertDefinition alert = result.Value.Get("AL1");
            Assert.That(alert.Text, Is.EqualTo("Trafic; sortant"));
            Assert.That(alert.Source, Is.EqualTo("Pare-feu"));
            Assert.That(alert.Severity, Is.EqualTo(AlertSeverity.High));
            Assert.That(alert.IsTruePositive, Is.True);
        }

        [TestCase("AL1;Text;EDR;severe;true;1\n", "severity")]
        [TestCase("AL1;Text;EDR;low;yes;1\n", "vrai_faux")]
        [TestCase("AL1;;EDR;low;false;1\n", "texte")]
        [TestCase("AL1;Text;EDR;low;false\n", "columns")]
        [TestCase("AL1;A;EDR;low;false;1\nAL1;B;EDR;low;false;1\n", "already defined")]
        public void Read_BadRow_FailsWithItsLine(string rows, string expected)
        {
            AlertLoadResult<AlertCatalog> result = AlertCatalogCsvReader.Read(Header + rows);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(string.Join("; ", result.Errors), Does.Contain(expected).And.Contain("line "));
        }

        [Test]
        public void Read_MissingColumn_Fails()
        {
            AlertLoadResult<AlertCatalog> result = AlertCatalogCsvReader.Read("id;texte;source;gravite\n");

            Assert.That(string.Join("; ", result.Errors), Does.Contain("vrai_faux"));
        }
    }
}
