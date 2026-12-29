using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V340PetHandler = WowPacketParserModule.V3_4_0_45166.Parsers.PetHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V341342PetModeMappingValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_1_47612);
            yield return new TestCaseData(ClientVersionBuild.V3_4_1_49936);
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50063);
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50664);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetMode(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.AddRange(BitConverter.GetBytes((ushort)0x0102)); // PetModeAndOrders
            bytes.Add(3); // ReactState
            var packet = new Packet(bytes.ToArray(), 0x258C, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V340PetHandler.HandlePetMode343(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
