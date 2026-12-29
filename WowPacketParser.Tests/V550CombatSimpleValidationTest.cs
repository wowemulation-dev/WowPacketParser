using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550CombatHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CombatHandler;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550CombatSimpleValidationTest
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
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_65417);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_68101);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackStart(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x4C001B, V550CombatHandler.HandleAttackStartStart);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackStop(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0, 0, 0x80 }, 0x4C001C, V550CombatHandler.HandleAttackStartStop);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestThreatClear(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x46018A, V550CombatHandler.HandleClearThreatlist);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestThreatRemove(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x460189, V550CombatHandler.HandleRemoveThreatlist);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestThreatUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(1)); // ThreatListCount
            bytes.AddRange(new byte[2]); // TargetGUID
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Threat
            AssertParsed(build, bytes.ToArray(), 0x460188, V550CombatHandler.HandleThreatlistUpdate);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestHighestThreatUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(new byte[2]); // HighestThreatGUID
            bytes.AddRange(BitConverter.GetBytes(1u)); // ThreatListCount
            bytes.AddRange(new byte[2]); // TargetGUID
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Threat
            AssertParsed(build, bytes.ToArray(), 0x460187, V550CombatHandler.HandleHighestThreatlistUpdate);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAIReaction(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // Reaction
            AssertParsed(build, bytes.ToArray(), 0x460163, V550CombatHandler.HandleAIReaction);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBreakTarget(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x4C001A, V550CombatHandler.HandleBreakTarget);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCombatEventFailed(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x4C001D, V550CombatHandler.HandleAttackEventFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelRequested(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0, 0, 0, 0, 0x80 }, 0x4C001E, V550CombatHandler.HandleDuelRequested);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelCompleteUsesBit(ClientVersionBuild build)
        {
            var packet = AssertParsed(build, new byte[] { 0x01 }, 0x4C0023, V550CombatHandler.HandleDuelComplete);
            Assert.That(packet.Writer.ToString(), Does.Contain("Started: False"));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelWinner(ClientVersionBuild build)
        {
            // Two zero 6-bit lengths plus the Fled bit occupy two bytes; two UInt32 realm addresses follow.
            AssertParsed(build, new byte[10], 0x4C0024, V550CombatHandler.HandleDuelWinner);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCanDuelResultReadsTwoBits(ClientVersionBuild build)
        {
            var packet = AssertParsed(build, new byte[] { 0, 0, 0xC0 }, 0x4C0025, V550CombatHandler.HandleCanDuelResult);
            Assert.That(packet.Writer.ToString(), Does.Contain("Result: True"));
            Assert.That(packet.Writer.ToString(), Does.Contain("UnkBit: True"));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestClearTarget(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x4C0026, V550SpellHandler.HandleClearTarget);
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
            AssertParsed(build, bytes.ToArray(), 0x4C0028, V550CombatHandler.HandlePvPCredit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackSwingError(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0 }, 0x4C002A, V550CombatHandler.HandleAttackSwingError);
        }
    }
}
