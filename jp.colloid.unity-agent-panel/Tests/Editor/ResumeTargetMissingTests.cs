using System.Collections.Generic;
using Colloid.AgentPanel.Core.Client;
using Colloid.AgentPanel.Core.Protocol;
using NUnit.Framework;

namespace Colloid.AgentPanel.Tests
{
    /// <summary>
    /// The CLI's answer to a --resume id it no longer has, as AgentClient
    /// reports it (docs/design-notes/2027-01-01-resume-target-missing.md).
    /// The result line is captured from CLI 2.1.358.
    /// </summary>
    [TestFixture]
    public class ResumeTargetMissingTests
    {
        internal const string SessionId = "11111111-2222-4333-8444-555555555555";

        internal const string CapturedResult =
            "{\"type\":\"result\",\"subtype\":\"error_during_execution\",\"duration_ms\":0,"
            + "\"duration_api_ms\":0,\"is_error\":true,\"num_turns\":0,\"stop_reason\":null,"
            + "\"session_id\":\"" + SessionId + "\",\"total_cost_usd\":0,\"usage\":{\"input_tokens\":0,"
            + "\"output_tokens\":0},\"modelUsage\":{},\"permission_denials\":[],"
            + "\"errors\":[\"No conversation found with session ID: " + SessionId + "\"],"
            + "\"startup_failure_reason\":\"resume_target_not_found\",\"result_index\":0}";

        private FakeCliProcess _fake;
        private AgentClient _client;

        [SetUp]
        public void SetUp()
        {
            _fake = new FakeCliProcess();
            _client = new AgentClient(_fake);
        }

        [TearDown]
        public void TearDown()
        {
            _client.Dispose();
        }

        private void Start(string resumeId)
        {
            _client.Start(new AgentClientOptions
            {
                CliPath = "C:/fake/claude.exe",
                WorkingDirectory = "C:/fake/project",
                ResumeSessionId = resumeId
            });
        }

        [Test]
        public void StartupFailure_NeverReachesReady_AndIsNotATurn()
        {
            var states = new List<AgentClientState>();
            int turns = 0;
            int startupFailures = 0;
            int deaths = 0;
            _client.StateChanged += (from, to) => states.Add(to);
            _client.TurnCompleted += _ => turns++;
            _client.StartupFailed += _ => startupFailures++;
            _client.ProcessDied += _ => deaths++;
            Start(SessionId);

            _fake.ScriptLine(CapturedResult);
            _client.Pump(50, 50.0);
            Assert.AreEqual(AgentClientState.Starting, _client.State,
                "Ready would send queued messages into a process that is exiting");
            _fake.SimulateExit();
            _client.Pump(50, 50.0);

            CollectionAssert.AreEqual(
                new[] { AgentClientState.Starting, AgentClientState.Errored }, states);
            Assert.AreEqual(0, turns);
            Assert.AreEqual(1, startupFailures);
            Assert.AreEqual(1, deaths);
            Assert.IsTrue(_client.ResumeTargetMissing);
        }

        [Test]
        public void ErrorTextAlone_IsRecognized()
        {
            Start(SessionId);
            _fake.ScriptLine(CapturedResult.Replace(
                ",\"startup_failure_reason\":\"resume_target_not_found\"", string.Empty));
            _client.Pump(50, 50.0);
            Assert.IsTrue(_client.ResumeTargetMissing);
            Assert.AreEqual(AgentClientState.Starting, _client.State);
        }

        [Test]
        public void StderrAlone_IsRecognized()
        {
            Start(SessionId);
            _fake.ErrorOutput.Enqueue("No conversation found with session ID: " + SessionId);
            _fake.SimulateExit();
            bool missingAtDeath = false;
            _client.ProcessDied += _ => missingAtDeath = _client.ResumeTargetMissing;
            _client.Pump(50, 50.0);
            Assert.IsTrue(missingAtDeath);
        }

        [Test]
        public void OtherDeaths_AreNotMistakenForIt()
        {
            Start(SessionId);
            _fake.ErrorOutput.Enqueue("Invalid API key");
            _fake.SimulateExit();
            _client.Pump(50, 50.0);
            Assert.AreEqual(AgentClientState.Errored, _client.State);
            Assert.IsFalse(_client.ResumeTargetMissing);
        }

        [Test]
        public void StderrText_WithoutAResume_IsIgnored()
        {
            Start(null);
            _fake.ErrorOutput.Enqueue("No conversation found with session ID: x");
            _client.Pump(50, 50.0);
            Assert.IsFalse(_client.ResumeTargetMissing);
        }
    }
}
