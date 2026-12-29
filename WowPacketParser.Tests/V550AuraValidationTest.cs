using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;
using V550SpellHandler1158 = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler1158;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550AuraValidationTest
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

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, int opcode)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = NewPacket(bytes, opcode);
            if (build == ClientVersionBuild.V5_5_0_61735 || build == ClientVersionBuild.V5_5_4_70032)
                V550SpellHandler.HandleAuraUpdate(packet);
            else
                V550SpellHandler1158.HandleAuraUpdate(packet);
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
        public void TestAuraUpdateEmpty(ClientVersionBuild build)
        {
            // UpdateAll bit + 9-bit AurasCount in two bytes, no entries, PackedGuid128 UnitGUID.
            AssertParsed(build, new byte[4], 0x660011);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAuraUpdateOneNoAura(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0x00); // UpdateAll = false and first seven bits of count
            bytes.Add(0x40); // Last two bits of 9-bit count = 1
            bytes.AddRange(new byte[2]); // Slot
            bytes.Add(0x00); // HasAura = false
            bytes.AddRange(new byte[2]); // UnitGUID
            AssertParsed(build, bytes.ToArray(), 0x660011);
        }
    }
}
