using Colloid.AgentPanel.Core.Acp;
using Colloid.AgentPanel.Core.Client;
using Colloid.AgentPanel.Integration;
using Colloid.AgentPanel.Model;
using Colloid.AgentPanel.UI;
using NUnit.Framework;

namespace Colloid.AgentPanel.Tests
{
    /// <summary>
    /// AgentHub's reaction to a session the CLI deleted: a new session that
    /// inherits the conversation, instead of three identical reconnects and
    /// a dead panel (docs/design-notes/2027-01-01-resume-target-missing.md).
    /// </summary>
    [TestFixture]
    public class AgentHubMissingSessionTests
    {
        private FakeCliProcess _fake;
        private AgentClient _client;
        private AgentBackend _savedBackend;

        [SetUp]
        public void SetUp()
        {
            _savedBackend = PanelStateStore.instance.Settings.agentBackend;
            PanelStateStore.instance.Settings.agentBackend = AgentBackend.ClaudeCode;
            AgentHub.ResetForTests();
            _fake = new FakeCliProcess();
            _client = new AgentClient(_fake);
            AgentHub.WireClientForTests(_client);
            AgentHub.WireProcessDiedForTests(_client);
            AgentHub.SetClientForTests(_client);
            SessionStateBridge.HandoverPendingFrom = -1;
            SessionStateBridge.LostSessionId = string.Empty;
            AgentHub.Session.sessionId = ResumeTargetMissingTests.SessionId;
            SessionStateBridge.CurrentSessionId = ResumeTargetMissingTests.SessionId;
        }

        [TearDown]
        public void TearDown()
        {
            AgentHub.SetClientForTests(null);
            _client.Dispose();
            // Also drops the restart OnProcessDied scheduled.
            AgentHub.ResetForTests();
            SessionStateBridge.HandoverPendingFrom = -1;
            SessionStateBridge.LostSessionId = string.Empty;
            SessionStateBridge.CurrentSessionId = string.Empty;
            PanelStateStore.instance.Settings.agentBackend = _savedBackend;
        }

        private void DieOnResume(string resultLine)
        {
            _client.Start(new AgentClientOptions
            {
                CliPath = "C:/fake/claude.exe",
                WorkingDirectory = "C:/fake/project",
                ResumeSessionId = ResumeTargetMissingTests.SessionId
            });
            if (resultLine != null)
            {
                _fake.ScriptLine(resultLine);
            }
            _fake.SimulateExit();
            _client.Pump(50, 50.0);
        }

        private static void AddUserMessage(string text)
        {
            var message = new ChatMessage { role = ChatMessage.RoleUser };
            message.Add(ChatMessageBlock.MakeText(text));
            AgentHub.Session.AddMessage(message);
        }

        private static string LastNote()
        {
            ChatMessage last = AgentHub.Session.messages[AgentHub.Session.messages.Count - 1];
            return last.blocks[0].text;
        }

        [Test]
        public void MissingSession_DropsTheId_KeepsTheTranscript_AndArmsTheHandover()
        {
            AddUserMessage("make the door open");
            DieOnResume(ResumeTargetMissingTests.CapturedResult);

            Assert.AreEqual(string.Empty, AgentHub.Session.sessionId);
            Assert.AreEqual(string.Empty, SessionStateBridge.CurrentSessionId);
            Assert.AreEqual(ResumeTargetMissingTests.SessionId, SessionStateBridge.LostSessionId);
            Assert.AreEqual((int)AgentBackend.ClaudeCode, SessionStateBridge.HandoverPendingFrom);
            Assert.AreEqual(2, AgentHub.Session.messages.Count, "the transcript plus one note");
            Assert.AreEqual(L10n.S.HubSessionDataMissingNote, LastNote());
            Assert.IsFalse(AgentHub.IsCrashLoopSuspended);
        }

        [Test]
        public void MissingSession_WithNothingToCarryOver_SaysNothing()
        {
            DieOnResume(ResumeTargetMissingTests.CapturedResult);
            Assert.AreEqual(string.Empty, AgentHub.Session.sessionId);
            Assert.AreEqual(-1, SessionStateBridge.HandoverPendingFrom);
            Assert.AreEqual(0, AgentHub.Session.messages.Count);
        }

        [Test]
        public void AnyOtherDeath_StillRetriesTheSameSession()
        {
            AddUserMessage("make the door open");
            DieOnResume(null);
            Assert.AreEqual(ResumeTargetMissingTests.SessionId, AgentHub.Session.sessionId);
            Assert.AreEqual(-1, SessionStateBridge.HandoverPendingFrom);
            Assert.AreEqual(L10n.F(L10n.S.HubProcessDiedReconnectingFmt, "process exited"), LastNote());
        }
    }
}
