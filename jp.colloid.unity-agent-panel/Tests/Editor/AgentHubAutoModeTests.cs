using Colloid.AgentPanel.Core.Client;
using Colloid.AgentPanel.Core.Json;
using Colloid.AgentPanel.Integration;
using Colloid.AgentPanel.Model;
using Colloid.AgentPanel.Ops;
using Colloid.AgentPanel.UI;
using NUnit.Framework;

namespace Colloid.AgentPanel.Tests
{
    /// <summary>
    /// UapAutoApproveLevel.Auto (design note
    /// docs/design-notes/2027-01-01-auto-mode-level.md): the CLI decides, so
    /// what the hub has to get right is the mode it runs the CLI in, the
    /// refusals that must hold although no can_use_tool arrives, and the
    /// card of a request the CLI settles by itself. Wire shapes as measured
    /// against CLI 2.1.358.
    /// </summary>
    [TestFixture]
    public class AgentHubAutoModeTests
    {
        private FakeCliProcess _fake;
        private AgentClient _client;
        private PanelSettings _settings;
        private UapAutoApproveLevel _originalLevel;
        private bool _originalGate;
        private bool _originalUloop;
        private bool _originalSkip;
        private string _originalMode;

        [SetUp]
        public void SetUp()
        {
            _settings = PanelStateStore.instance.Settings;
            _originalLevel = _settings.autoApproveLevel;
            _originalGate = _settings.uapScriptGateEnabled;
            _originalUloop = _settings.uloopAgentUseEnabled;
            _originalSkip = _settings.dangerouslySkipPermissions;
            _originalMode = _settings.permissionMode;
            _settings.autoApproveLevel = UapAutoApproveLevel.Auto;
            _settings.uapScriptGateEnabled = true;
            _settings.uloopAgentUseEnabled = false;
            _settings.dangerouslySkipPermissions = false;
            _settings.permissionMode = "default";
            AgentHub.ResetForTests();
            _fake = new FakeCliProcess();
            _client = new AgentClient(_fake);
            AgentHub.WireClientForTests(_client);
            AgentHub.WireControlRequestResolvedForTests(_client);
            AgentHub.SetClientForTests(_client);
            _client.Start(new AgentClientOptions
            {
                CliPath = "C:/fake/claude.exe",
                WorkingDirectory = "C:/fake/project"
            });
            Feed("{\"type\":\"system\",\"subtype\":\"init\",\"session_id\":\"s1\",\"permissionMode\":\"auto\"}");
        }

        [TearDown]
        public void TearDown()
        {
            AgentHub.SetClientForTests(null);
            _client.Dispose();
            AgentHub.ResetForTests();
            _settings.autoApproveLevel = _originalLevel;
            _settings.uapScriptGateEnabled = _originalGate;
            _settings.uloopAgentUseEnabled = _originalUloop;
            _settings.dangerouslySkipPermissions = _originalSkip;
            _settings.permissionMode = _originalMode;
        }

        private void Feed(string line)
        {
            _fake.ScriptLine(line);
            while (_client.Pump(50, 50.0) > 0)
            {
            }
        }

        private void FeedMode(string mode)
        {
            Feed("{\"type\":\"system\",\"subtype\":\"status\",\"status\":null,\"permissionMode\":\"" + mode + "\"}");
        }

        private void FeedBashCard(string requestId)
        {
            Feed("{\"type\":\"control_request\",\"request_id\":\"" + requestId
                + "\",\"request\":{\"subtype\":\"can_use_tool\",\"tool_name\":\"Bash\",\"input\":{\"command\":\"git status\"}}}");
        }

        private JsonNode FeedHook(string toolName, string inputJson)
        {
            Feed("{\"type\":\"control_request\",\"request_id\":\"h1\",\"request\":{\"subtype\":\"hook_callback\","
                + "\"callback_id\":\"uap_checkpoint\",\"input\":{\"hook_event_name\":\"PreToolUse\",\"tool_name\":\""
                + toolName + "\",\"tool_input\":" + inputJson + "}}}");
            return Last()["response"]["response"]["hookSpecificOutput"];
        }

        private JsonNode Last()
        {
            return JsonParser.Parse(_fake.WrittenLines[_fake.WrittenLines.Count - 1]);
        }

        private int CountModeRequests(string mode)
        {
            int count = 0;
            foreach (string line in _fake.WrittenLines)
            {
                JsonNode request = JsonParser.Parse(line)["request"];
                if (request["subtype"].AsString(null) == "set_permission_mode"
                    && request["mode"].AsString(null) == mode)
                {
                    count++;
                }
            }
            return count;
        }

        // -- the mode the CLI runs in ------------------------------------------

        [Test]
        public void ResolvePermissionMode_FollowsTheLevel_ExceptWhenEverythingIsSkipped()
        {
            Assert.AreEqual("auto", AgentHub.ResolvePermissionMode());
            _settings.dangerouslySkipPermissions = true;
            Assert.AreEqual("default", AgentHub.ResolvePermissionMode());
        }

        [Test]
        public void EnteringAndLeavingAuto_SwitchesTheRunningSession()
        {
            AgentHub.ApplyAutoApproveLevelChanged(UapAutoApproveLevel.ReadOnly);
            Assert.AreEqual(1, CountModeRequests("auto"));

            _settings.autoApproveLevel = UapAutoApproveLevel.ReadOnly;
            AgentHub.ApplyAutoApproveLevelChanged(UapAutoApproveLevel.Auto);
            Assert.AreEqual(1, CountModeRequests("default"));
        }

        [Test]
        public void ChangeBetweenOtherLevels_LeavesTheModeAlone()
        {
            _settings.autoApproveLevel = UapAutoApproveLevel.Undoable;
            int before = _fake.WrittenLines.Count;
            AgentHub.ApplyAutoApproveLevelChanged(UapAutoApproveLevel.ReadOnly);
            Assert.AreEqual(before, _fake.WrittenLines.Count);
        }

        [Test]
        public void ApprovedPlan_ReturnsToAuto_Once()
        {
            FeedMode("plan");
            Assert.AreEqual(0, CountModeRequests("auto"));
            FeedMode("default");
            Assert.AreEqual(1, CountModeRequests("auto"));
            FeedMode("auto");
            Assert.AreEqual(1, CountModeRequests("auto"));
        }

        [Test]
        public void ApprovedPlan_AtAnotherLevel_IsLeftToTheCli()
        {
            _settings.autoApproveLevel = UapAutoApproveLevel.AllTools;
            FeedMode("plan");
            FeedMode("default");
            Assert.AreEqual(0, CountModeRequests("auto"));
        }

        [Test]
        public void InitInDefault_AsksForAuto_BeforeSayingAnything()
        {
            int before = AgentHub.Session.messages.Count;
            AgentHub.NoteInitPermissionMode("auto");
            Assert.AreEqual(0, CountModeRequests("auto"));
            AgentHub.NoteInitPermissionMode("default");
            Assert.AreEqual(1, CountModeRequests("auto"));
            Assert.AreEqual(before, AgentHub.Session.messages.Count);

            Answer(true, null);
            Assert.AreEqual(before, AgentHub.Session.messages.Count);
        }

        [Test]
        public void InitInDefault_AtAnotherLevel_AsksNothing()
        {
            _settings.autoApproveLevel = UapAutoApproveLevel.ReadOnly;
            AgentHub.NoteInitPermissionMode("default");
            Assert.AreEqual(0, CountModeRequests("auto"));
        }

        [Test]
        public void AutoModeRefused_IsSaidOnce()
        {
            int before = AgentHub.Session.messages.Count;
            for (int i = 0; i < 2; i++)
            {
                AgentHub.NoteInitPermissionMode("default");
                Answer(false, "Cannot set permission mode to auto: auto mode unavailable for this model");
            }
            Assert.AreEqual(before + 1, AgentHub.Session.messages.Count);
        }

        [Test]
        public void AutoModeNotKnownYet_IsAskedAgain_AndSaidOnlyAfterTheLastTry()
        {
            const string notYet = "Cannot set permission mode to auto: auto mode availability is not known yet; ask again";
            int before = AgentHub.Session.messages.Count;
            AgentHub.NoteInitPermissionMode("default");
            for (int i = 0; i < 5; i++)
            {
                Answer(false, notYet);
                Assert.AreEqual(before, AgentHub.Session.messages.Count);
                AgentHub.AskForAutoModeAgain();
                Assert.AreEqual(i + 2, CountModeRequests("auto"));
            }
            Answer(false, notYet);
            Assert.AreEqual(before + 1, AgentHub.Session.messages.Count);
        }

        [TestCase("Cannot set permission mode to auto: auto mode disabled by settings", "disableAutoMode")]
        [TestCase("Cannot set permission mode to auto: auto mode is unavailable for your plan", "plan")]
        [TestCase("Cannot set permission mode to auto: auto mode unavailable while fast mode is on", "fast mode off")]
        [TestCase("Cannot set permission mode to auto: auto mode unavailable for this model", "some-model")]
        [TestCase("Cannot set permission mode to auto: a new reason", "answer: a new reason")]
        public void AutoModeRefusal_NamesTheReason(string error, string expected)
        {
            StringAssert.Contains(expected, AutoModeRefusal.Describe(error, "some-model", new UiStrings()));
        }

        private void Answer(bool success, string error)
        {
            string requestId = Last()["request_id"].AsString();
            Feed("{\"type\":\"control_response\",\"response\":{\"subtype\":\"" + (success ? "success" : "error")
                + "\",\"request_id\":\"" + requestId + "\""
                + (success ? ",\"response\":{\"mode\":\"auto\"}" : ",\"error\":\"" + error + "\"") + "}}");
        }

        [Test]
        public void DefaultChangedNote_IsSaidOnce_AndOnlyWhileTheLevelIsAuto()
        {
            try
            {
                int before = AgentHub.Session.messages.Count;
                _settings.autoApproveDefaultNoticePending = true;
                AgentHub.AppendAutoApproveDefaultNoteIfPending();
                AgentHub.AppendAutoApproveDefaultNoteIfPending();
                Assert.AreEqual(before + 1, AgentHub.Session.messages.Count);

                _settings.autoApproveLevel = UapAutoApproveLevel.Ask;
                _settings.autoApproveDefaultNoticePending = true;
                AgentHub.AppendAutoApproveDefaultNoteIfPending();
                Assert.AreEqual(before + 1, AgentHub.Session.messages.Count);
                Assert.IsFalse(_settings.autoApproveDefaultNoticePending);
            }
            finally
            {
                _settings.autoApproveDefaultNoticePending = false;
            }
        }

        // -- refusals that no longer have a can_use_tool to answer -------------

        [Test]
        public void ScriptGate_RefusesThroughTheHook()
        {
            JsonNode output = FeedHook("Write", "{\"file_path\":\"Assets/Foo/Bar.cs\",\"content\":\"x\"}");
            Assert.AreEqual("deny", output["permissionDecision"].AsString(null));
            Assert.AreEqual(ScriptGate.DenyMessage, output["permissionDecisionReason"].AsString(null));
        }

        [Test]
        public void UloopOff_RefusesThroughTheHook()
        {
            JsonNode output = FeedHook("Bash", "{\"command\":\"uloop compile\"}");
            Assert.AreEqual("deny", output["permissionDecision"].AsString(null));
            Assert.AreEqual(UloopAgentUsePolicy.DenyMessage, output["permissionDecisionReason"].AsString(null));
        }

        [Test]
        public void OrdinaryCall_PassesTheHook_AndSoDoesAGatedOneAtOtherLevels()
        {
            Assert.IsNull(FeedHook("Bash", "{\"command\":\"git status\"}")["permissionDecision"].AsString(null));

            _settings.autoApproveLevel = UapAutoApproveLevel.ReadOnly;
            Assert.IsNull(FeedHook("Write", "{\"file_path\":\"Assets/Foo/Bar.cs\"}")["permissionDecision"].AsString(null),
                "below Auto the can_use_tool path answers, as before");
        }

        // -- requests the CLI settles itself ------------------------------------

        [Test]
        public void Cancel_TakesTheCardDown_AndShowsTheNextOne()
        {
            FeedBashCard("p1");
            FeedBashCard("p2");
            Assert.AreEqual("p1", AgentHub.PendingPermission.RequestId);
            int written = _fake.WrittenLines.Count;

            Feed("{\"type\":\"control_cancel_request\",\"request_id\":\"p1\"}");
            Assert.AreEqual("p2", AgentHub.PendingPermission.RequestId);

            Feed("{\"type\":\"control_cancel_request\",\"request_id\":\"p2\"}");
            Assert.IsNull(AgentHub.PendingPermission);
            Assert.AreNotEqual(AgentClientState.WaitingPermission, _client.State);
            Assert.AreEqual(written, _fake.WrittenLines.Count, "a withdrawn request gets no answer");
        }

        [Test]
        public void Cancel_OfAQueuedOrUnknownRequest_KeepsTheCard()
        {
            FeedBashCard("p1");
            FeedBashCard("p2");
            Feed("{\"type\":\"control_cancel_request\",\"request_id\":\"p2\"}");
            Feed("{\"type\":\"control_cancel_request\",\"request_id\":\"nope\"}");
            Assert.AreEqual("p1", AgentHub.PendingPermission.RequestId);
            Assert.AreEqual(0, _client.QueuedPermissionCount);
        }
    }
}
