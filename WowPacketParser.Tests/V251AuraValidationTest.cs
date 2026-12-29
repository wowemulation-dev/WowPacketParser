using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V251SpellHandler = WowPacketParserModule.V2_5_1_38707.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V251AuraValidationTest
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
            V251SpellHandler.HandleAuraUpdate(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V2_5_1_38644);
            yield return new TestCaseData(ClientVersionBuild.V2_5_1_39640);
            yield return new TestCaseData(ClientVersionBuild.V2_5_2_39926);
            yield return new TestCaseData(ClientVersionBuild.V2_5_2_41510);
            yield return new TestCaseData(ClientVersionBuild.V2_5_3_41812);
            yield return new TestCaseData(ClientVersionBuild.V2_5_3_42598);
            yield return new TestCaseData(ClientVersionBuild.V2_5_4_42800);
            yield return new TestCaseData(ClientVersionBuild.V2_5_4_44833);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAuraUpdateEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x2C22);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAuraUpdateOneNoAura(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0x00); // UpdateAll = false and first seven bits of count
            bytes.Add(0x40); // Last two bits of 9-bit count = 1
            bytes.Add(0x00); // Slot (byte)
            bytes.Add(0x00); // HasAura = false
            bytes.AddRange(new byte[2]); // UnitGUID
            AssertParsed(build, bytes.ToArray(), 0x2C22);
        }
    }
}
