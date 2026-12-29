using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V340SpellHandler = WowPacketParserModule.V3_4_0_45166.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V344AuraValidationTest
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
            V340SpellHandler.HandleAuraUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_59817);
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_61581);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_61815);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_63697);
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
            bytes.AddRange(new byte[2]); // Slot
            bytes.Add(0x00); // HasAura = false
            bytes.AddRange(new byte[2]); // UnitGUID
            AssertParsed(build, bytes.ToArray(), 0x520011);
        }
    }
}
