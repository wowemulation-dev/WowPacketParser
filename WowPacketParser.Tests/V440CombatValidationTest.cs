using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V440CombatHandler = WowPacketParserModule.V4_4_0_54481.Parsers.CombatHandler;
using V440SpellHandler = WowPacketParserModule.V4_4_0_54481.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V440CombatValidationTest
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
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_54481);
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_57244);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_57294);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_59069);
            yield return new TestCaseData(ClientVersionBuild.V4_4_2_59185);
            yield return new TestCaseData(ClientVersionBuild.V4_4_2_60895);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBreakTarget(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x41001A, V440CombatHandler.HandleBreakTarget);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackStart(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x41001B, V440CombatHandler.HandleAttackStartStart);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackStop(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0, 0, 0x80 }, 0x41001C, V440CombatHandler.HandleAttackStartStop);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCombatEventFailed(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x41001D, V440CombatHandler.HandleAttackEventFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelRequested(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0, 0, 0, 0, 0x80 }, 0x41001E, V440CombatHandler.HandleDuelRequested);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelCompleteUsesBit(ClientVersionBuild build)
        {
            var packet = AssertParsed(build, new byte[] { 0x01 }, 0x410023, V440CombatHandler.HandleDuelComplete);
            Assert.That(packet.Writer.ToString(), Does.Contain("Started: False"));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDuelWinner(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[10], 0x410024, V440CombatHandler.HandleDuelWinner);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCanDuelResultReadsTwoBits(ClientVersionBuild build)
        {
            var packet = AssertParsed(build, new byte[] { 0, 0, 0xC0 }, 0x410025, V440CombatHandler.HandleCanDuelResult);
            Assert.That(packet.Writer.ToString(), Does.Contain("Result: True"));
            Assert.That(packet.Writer.ToString(), Does.Contain("UnkBit: True"));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestClearTarget(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x410026, V440SpellHandler.HandleClearTarget);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvPCredit(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // OriginalHonor
            bytes.AddRange(BitConverter.GetBytes(0)); // Honor
            bytes.AddRange(new byte[2]); // Target
            bytes.AddRange(BitConverter.GetBytes(0)); // Rank (32-bit in Cata)
            bytes.Add(0x80); // ForceHonorable bit
            AssertParsed(build, bytes.ToArray(), 0x410028, V440CombatHandler.HandlePvPCredit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAttackSwingError(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0 }, 0x41002A, V440CombatHandler.HandleAttackSwingError);
        }
    }
}
