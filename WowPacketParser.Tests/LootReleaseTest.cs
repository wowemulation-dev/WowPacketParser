using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class LootReleaseTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140LootReleaseConsumesTwoPackedGuids()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var packet = new Packet(new byte[] { 0, 0, 0, 0 }, 0x2613, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            LootHandler.HandleLootReleaseResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(4));
        }
    }
}
