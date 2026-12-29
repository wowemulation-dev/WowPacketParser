using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550BattlegroundHandler = WowPacketParserModule.V5_5_0_61735.Parsers.BattlegroundHandler;
using V550ChatHandler = WowPacketParserModule.V5_5_0_61735.Parsers.ChatHandler;
using V550InstanceHandler = WowPacketParserModule.V5_5_0_61735.Parsers.InstanceHandler;
using V550MiscHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MiscellaneousHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553ChatPlayerSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_67509);
        }

        private static void AssertParsed(ClientVersionBuild build, int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static bool HasRegisteredParser(Type type, string methodName, Opcode opcode)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChatPlayerAmbiguous(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550ChatHandler), "HandleChatPlayerAmbiguous",
                Opcode.SMSG_CHAT_PLAYER_AMBIGUOUS), Is.True);

            AssertParsed(build, 0x3F0004, new byte[2], V550ChatHandler.HandleChatPlayerAmbiguous);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChatRestricted(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550ChatHandler), "HandleChatRestricted",
                Opcode.SMSG_CHAT_RESTRICTED), Is.True);

            AssertParsed(build, 0x3F0007, new byte[4], V550ChatHandler.HandleChatRestricted);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRaidInstanceMessage(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550InstanceHandler), "HandleRaidInstanceMessage",
                Opcode.SMSG_RAID_INSTANCE_MESSAGE), Is.True);

            AssertParsed(build, 0x3F000A, new byte[18], V550InstanceHandler.HandleRaidInstanceMessage);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDefenseMessage(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550ChatHandler), "HandleDefenseMessage",
                Opcode.SMSG_DEFENSE_MESSAGE), Is.True);

            AssertParsed(build, 0x3F000C, new byte[6], V550ChatHandler.HandleDefenseMessage);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChatPlayerNotFound(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550ChatHandler), "HandleChatPlayerNotFound",
                Opcode.SMSG_CHAT_PLAYER_NOTFOUND), Is.True);

            AssertParsed(build, 0x3F000D, new byte[2], V550ChatHandler.HandleChatPlayerNotFound);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestChatCanLocalWhisperTargetResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550ChatHandler), "HandleChatCanLocalWhisperTargetResponse",
                Opcode.SMSG_CHAT_CAN_LOCAL_WHISPER_TARGET_RESPONSE), Is.True);

            AssertParsed(build, 0x3F0022, new byte[6], V550ChatHandler.HandleChatCanLocalWhisperTargetResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestInvalidatePlayer(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscHandler), "HandleReadGuid",
                Opcode.SMSG_INVALIDATE_PLAYER), Is.True);

            AssertParsed(build, 0x4E0007, new byte[2], V550MiscHandler.HandleReadGuid);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestReportPvPPlayerAfkResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleReportPvPPlayerAfkResult",
                Opcode.SMSG_REPORT_PVP_PLAYER_AFK_RESULT), Is.True);

            AssertParsed(build, 0x4E0009, new byte[5], V550BattlegroundHandler.HandleReportPvPPlayerAfkResult);
        }
    }
}
