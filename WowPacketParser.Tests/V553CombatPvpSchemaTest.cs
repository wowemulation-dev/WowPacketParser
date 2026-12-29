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
using V550CombatHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CombatHandler;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553CombatPvpSchemaTest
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
        public void TestCapturePointRemoved(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleCapturePointRemoved",
                Opcode.SMSG_CAPTURE_POINT_REMOVED), Is.True);

            AssertParsed(build, 0x400008, new byte[2], V550BattlegroundHandler.HandleCapturePointRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPlayerJoined(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleBattlegroundPlayerJoined",
                Opcode.SMSG_BATTLEGROUND_PLAYER_JOINED), Is.True);

            AssertParsed(build, 0x400009, new byte[2], V550BattlegroundHandler.HandleBattlegroundPlayerJoined);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPlayerLeft(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleBattlegroundPlayerJoined",
                Opcode.SMSG_BATTLEGROUND_PLAYER_LEFT), Is.True);

            AssertParsed(build, 0x40000A, new byte[2], V550BattlegroundHandler.HandleBattlegroundPlayerJoined);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBreakTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CombatHandler), "HandleBreakTarget",
                Opcode.SMSG_BREAK_TARGET), Is.True);

            AssertParsed(build, 0x40001A, new byte[2], V550CombatHandler.HandleBreakTarget);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackStart(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CombatHandler), "HandleAttackStartStart",
                Opcode.SMSG_ATTACK_START), Is.True);

            AssertParsed(build, 0x40001B, new byte[4], V550CombatHandler.HandleAttackStartStart);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackStop(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CombatHandler), "HandleAttackStartStop",
                Opcode.SMSG_ATTACK_STOP), Is.True);

            var bytes = new byte[] { 0, 0, 0, 0, 0x80 }; // two zero GUID masks + NowDead
            AssertParsed(build, 0x40001C, bytes, V550CombatHandler.HandleAttackStartStop);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelRequested(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CombatHandler), "HandleDuelRequested",
                Opcode.SMSG_DUEL_REQUESTED), Is.True);

            var bytes = new byte[] { 0, 0, 0, 0, 0, 0, 0x80 }; // three zero GUID masks + ToTheDeath
            AssertParsed(build, 0x40001E, bytes, V550CombatHandler.HandleDuelRequested);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelComplete(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CombatHandler), "HandleDuelComplete",
                Opcode.SMSG_DUEL_COMPLETE), Is.True);

            AssertParsed(build, 0x400023, new byte[] { 0x80 }, V550CombatHandler.HandleDuelComplete);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelWinner(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CombatHandler), "HandleDuelWinner",
                Opcode.SMSG_DUEL_WINNER), Is.True);

            AssertParsed(build, 0x400024, new byte[10], V550CombatHandler.HandleDuelWinner);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCanDuelResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CombatHandler), "HandleCanDuelResult",
                Opcode.SMSG_CAN_DUEL_RESULT), Is.True);

            AssertParsed(build, 0x400025, new byte[] { 0, 0, 0x80 }, V550CombatHandler.HandleCanDuelResult);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestClearTarget(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandleClearTarget",
                Opcode.SMSG_CLEAR_TARGET), Is.True);

            AssertParsed(build, 0x400026, new byte[2], V550SpellHandler.HandleClearTarget);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackSwingError(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550CombatHandler), "HandleAttackSwingError",
                Opcode.SMSG_ATTACK_SWING_ERROR), Is.True);

            AssertParsed(build, 0x40002A, new byte[] { 0x20 }, V550CombatHandler.HandleAttackSwingError);
        }
    }
}
