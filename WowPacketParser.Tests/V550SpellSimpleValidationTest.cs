using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;
using V550CombatLogHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CombatLogHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550SpellSimpleValidationTest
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

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, int opcode, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = NewPacket(bytes, opcode);
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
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
        public void TestSpellCooldown(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster
            bytes.Add(0); // Flags
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellCooldownsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // ForcedCooldown
            bytes.AddRange(BitConverter.GetBytes(0f)); // ModRate
            AssertParsed(build, bytes.ToArray(), 0x660005, V550SpellHandler.HandleSpellCooldown);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellInstakillLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Target
            bytes.AddRange(new byte[2]); // Caster
            bytes.AddRange(BitConverter.GetBytes(0u)); // SpellID
            AssertParsed(build, bytes.ToArray(), 0x660022, V550CombatLogHandler.HandleSpellInstakillLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCastFailed(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CastID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellXSpellVisual
            bytes.AddRange(BitConverter.GetBytes(0)); // Reason
            bytes.AddRange(BitConverter.GetBytes(0)); // FailedArg1
            bytes.AddRange(BitConverter.GetBytes(0)); // FailedArg2
            AssertParsed(build, bytes.ToArray(), 0x660048, V550SpellHandler.HandleCastFailed);
        }
    }
}
