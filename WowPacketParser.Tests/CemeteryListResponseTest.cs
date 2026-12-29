using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class CemeteryListResponseTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140CemeteryListCountIsUInt32()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var bytes = new byte[]
            {
                0x80,             // Is MicroDungeon true (bit 7)
                2, 0, 0, 0,       // Count = 2
                10, 0, 0, 0,      // Cemetery Id 10
                20, 0, 0, 0       // Cemetery Id 20
            };
            var packet = new Packet(bytes, 0x2592, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            MiscellaneousParsers.HandleRequestCemeteryListResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(13));
            Assert.That(writer.ToString(), Does.Contain("Count: 2"));
            Assert.That(writer.ToString(), Does.Contain("Cemetery Id: 10"));
            Assert.That(writer.ToString(), Does.Contain("Cemetery Id: 20"));
        }
    }
}
