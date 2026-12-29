using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V340CombatHandler = WowPacketParserModule.V3_4_0_45166.Parsers.CombatHandler;
using V340SpellHandler = WowPacketParserModule.V3_4_0_45166.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V340341CombatValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet NewPacket(byte[] bytes, int opcode)
        {
            return new Packet(bytes, opcode, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static Packet AssertParsed(ClientVersionBuild build, byte[] bytes, int opcode, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = NewPacket(bytes, opcode);
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            return packet;
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_0_45327);
            yield return new TestCaseData(ClientVersionBuild.V3_4_0_47168);
            yield return new TestCaseData(ClientVersionBuild.V3_4_1_47612);
            yield return new TestCaseData(ClientVersionBuild.V3_4_1_49936);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBreakTarget(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x293B, V340CombatHandler.HandleBreakTarget);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackStart(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x293C, V340CombatHandler.HandleAttackStartStart);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackStop(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0, 0, 0x80 }, 0x293D, V340CombatHandler.HandleAttackStartStop);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCombatEventFailed(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x293E, V340CombatHandler.HandleAttackEventFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelRequested(ClientVersionBuild build)
        {
            // 3.4.0/3.4.1 read three PackedGuid128 values with no ToTheDeath bit.
            AssertParsed(build, new byte[6], 0x293F, V340CombatHandler.HandleDuelRequested);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelCompleteUsesBit(ClientVersionBuild build)
        {
            var packet = AssertParsed(build, new byte[] { 0x01 }, 0x2944, V340CombatHandler.HandleDuelComplete);
            Assert.That(packet.Writer.ToString(), Does.Contain("Started: False"));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelWinner(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[10], 0x2945, V340CombatHandler.HandleDuelWinner);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCanDuelResultReadsOneBit(ClientVersionBuild build)
        {
            var packet = AssertParsed(build, new byte[] { 0, 0, 0x80 }, 0x2946, V340CombatHandler.HandleCanDuelResult);
            Assert.That(packet.Writer.ToString(), Does.Contain("Result: True"));
            Assert.That(packet.Writer.ToString(), Does.Not.Contain("UnkBit"));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestClearTarget(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x2947, V340SpellHandler.HandleClearTarget);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvPCredit(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // OriginalHonor
            bytes.AddRange(BitConverter.GetBytes(0)); // Honor
            bytes.AddRange(new byte[2]); // Target
            bytes.AddRange(BitConverter.GetBytes(0)); // Rank (32-bit, no trailing bit)
            AssertParsed(build, bytes.ToArray(), 0x2949, V340CombatHandler.HandlePvPCredit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackSwingError(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0 }, 0x294B, V340CombatHandler.HandleAttackSwingError);
        }
    }
}
