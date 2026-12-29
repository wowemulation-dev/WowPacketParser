using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550SpellHandler1158 = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler1158;
using V440SpellHandler = WowPacketParserModule.V4_4_0_54481.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V157158AuraValidationTest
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
            if (build == ClientVersionBuild.V1_15_7_60141 || build == ClientVersionBuild.V1_15_7_61582)
                V440SpellHandler.HandleAuraUpdateClassic(packet);
            else
                V550SpellHandler1158.HandleAuraUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_60141);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_61582);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_62797);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_63696);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAuraUpdateEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x520011);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAuraUpdateOneNoAura(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0x00); // UpdateAll = false and first seven bits of count
            bytes.Add(0x40); // Last two bits of 9-bit count = 1
            bytes.AddRange(new byte[2]); // Slot (UInt16 from 1.15.7)
            bytes.Add(0x00); // HasAura = false
            bytes.AddRange(new byte[2]); // UnitGUID
            AssertParsed(build, bytes.ToArray(), 0x520011);
        }
    }
}
