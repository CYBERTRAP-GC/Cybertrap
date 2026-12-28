using Cybertrap.Content.Alerts;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Alerts
{
    public sealed class AlertScriptLoaderTests
    {
        private static ItModel Model()
        {
            return ItModelLoader.Load(DataFiles.Read(DataFiles.ItModelPath)).Model;
        }

        private static AlertLoadResult<AlertScript> Load(string body)
        {
            return AlertScriptLoader.Load("{ \"schemaVersion\": 1, " + body + " }", AlertSample.Catalog(), Model());
        }

        [Test]
        public void Load_Cues_AreSortedByTimeAndResolved()
        {
            AlertLoadResult<AlertScript> result = Load(
                "\"cues\": [ { \"atGameSeconds\": 20, \"host\": \"srv-db-01\", \"action\": \"infect\" }," +
                " { \"atGameSeconds\": 5, \"alert\": \"noise\" } ]");

            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            Assert.That(result.Value.Cues[0].AlertId, Is.EqualTo(AlertSample.Noise));
            Assert.That(result.Value.Cues[0].HostIndex, Is.EqualTo(AlertRaised.NoHost));
            Assert.That(result.Value.Cues[1].HostIndex, Is.EqualTo(Model().HostIds.IndexOf("srv-db-01")));
            Assert.That(result.Value.Cues[1].HostAction, Is.EqualTo(ScriptedHostAction.Infect));
        }

        [TestCase("\"cues\": [ { \"atGameSeconds\": 1, \"alert\": \"nope\" } ]", "unknown alert")]
        [TestCase("\"cues\": [ { \"atGameSeconds\": 1, \"host\": \"nope\", \"alert\": \"noise\" } ]", "unknown host")]
        [TestCase("\"cues\": [ { \"atGameSeconds\": 1, \"action\": \"infect\" } ]", "needs a host")]
        [TestCase("\"cues\": [ { \"atGameSeconds\": 1, \"host\": \"srv-db-01\", \"action\": \"3\" } ]", "unknown action")]
        [TestCase("\"cues\": [ { \"atGameSeconds\": -1, \"alert\": \"noise\" } ]", "negative")]
        [TestCase("\"cues\": [ { \"atGameSeconds\": 1 } ]", "needs an alert or an action")]
        [TestCase("\"alertOnHostState\": { \"burning\": \"noise\" }", "unknown host state")]
        [TestCase("\"cue\": []", "cue")]
        public void Load_BadContent_Fails(string body, string expected)
        {
            AlertLoadResult<AlertScript> result = Load(body);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(string.Join("; ", result.Errors), Does.Contain(expected));
        }
    }
}
