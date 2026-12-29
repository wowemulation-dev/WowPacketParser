using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V440SpellHandler = WowPacketParserModule.V4_4_0_54481.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V11536AuraValidationTest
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
            V440SpellHandler.HandleAuraUpdateClassic(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_3_55515);
            yield return new TestCaseData(ClientVersionBuild.V1_15_3_56626);
            yield return new TestCaseData(ClientVersionBuild.V1_15_4_56738);
            yield return new TestCaseData(ClientVersionBuild.V1_15_4_57134);
            yield return new TestCaseData(ClientVersionBuild.V1_15_5_57638);
            yield return new TestCaseData(ClientVersionBuild.V1_15_5_58555);
            yield return new TestCaseData(ClientVersionBuild.V1_15_6_58797);
            yield return new TestCaseData(ClientVersionBuild.V1_15_6_59415);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAuraUpdateEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x510011);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAuraUpdateOneNoAura(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0x00); // UpdateAll = false and first seven bits of count
            bytes.Add(0x40); // Last two bits of 9-bit count = 1
            bytes.Add(0x00); // Slot (byte before 1.15.7)
            bytes.Add(0x00); // HasAura = false
            bytes.AddRange(new byte[2]); // UnitGUID
            AssertParsed(build, bytes.ToArray(), 0x510011);
        }
    }
}
