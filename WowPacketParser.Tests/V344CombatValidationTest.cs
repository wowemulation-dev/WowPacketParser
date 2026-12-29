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
    public class V344CombatValidationTest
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
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_59817);
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_61581);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_61815);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_63697);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBreakTarget(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x42001A, V340CombatHandler.HandleBreakTarget);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackStart(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x42001B, V340CombatHandler.HandleAttackStartStart);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackStop(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0, 0, 0x80 }, 0x42001C, V340CombatHandler.HandleAttackStartStop);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCombatEventFailed(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x42001D, V340CombatHandler.HandleAttackEventFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelRequested(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0, 0, 0, 0, 0x80 }, 0x42001E, V340CombatHandler.HandleDuelRequested);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelCompleteUsesBit(ClientVersionBuild build)
        {
            var packet = AssertParsed(build, new byte[] { 0x01 }, 0x420023, V340CombatHandler.HandleDuelComplete);
            Assert.That(packet.Writer.ToString(), Does.Contain("Started: False"));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelWinner(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[10], 0x420024, V340CombatHandler.HandleDuelWinner);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCanDuelResultReadsTwoBits(ClientVersionBuild build)
        {
            var packet = AssertParsed(build, new byte[] { 0, 0, 0xC0 }, 0x420025, V340CombatHandler.HandleCanDuelResult);
            Assert.That(packet.Writer.ToString(), Does.Contain("Result: True"));
            Assert.That(packet.Writer.ToString(), Does.Contain("UnkBit: True"));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestClearTarget(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x420026, V340SpellHandler.HandleClearTarget);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvPCredit(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // OriginalHonor
            bytes.AddRange(BitConverter.GetBytes(0)); // Honor
            bytes.AddRange(new byte[2]); // Target
            bytes.Add(0); // Rank
            bytes.Add(0x80); // ForceHonorable bit
            AssertParsed(build, bytes.ToArray(), 0x420028, V340CombatHandler.HandlePvPCredit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackSwingError(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0 }, 0x42002A, V340CombatHandler.HandleAttackSwingError);
        }
    }
}
