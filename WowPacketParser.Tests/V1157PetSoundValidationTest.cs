using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V440PetHandler = WowPacketParserModule.V4_4_0_54481.Parsers.PetHandler;
using V550PetHandler = WowPacketParserModule.V5_5_0_61735.Parsers.PetHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1157PetSoundValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_60141, false);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_63696, true);
        }

        private static void AssertParsed(ClientVersionBuild build, int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetActionSound(ClientVersionBuild build, bool useV55)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // Action
            if (useV55)
                AssertParsed(build, 0x3C013E, bytes.ToArray(), V550PetHandler.HandlePetSound);
            else
                AssertParsed(build, 0x3C013E, bytes.ToArray(), V440PetHandler.HandlePetSound);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetDismissSound(ClientVersionBuild build, bool useV55)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(11)); // CreatureDisplayInfoID
            bytes.AddRange(BitConverter.GetBytes(1.5f));
            bytes.AddRange(BitConverter.GetBytes(2.5f));
            bytes.AddRange(BitConverter.GetBytes(3.5f));
            if (useV55)
                AssertParsed(build, 0x3C013F, bytes.ToArray(), V550PetHandler.HandlePetDismissSound);
            else
                AssertParsed(build, 0x3C013F, bytes.ToArray(), V440PetHandler.HandlePetDismissSound);
        }
    }
}
