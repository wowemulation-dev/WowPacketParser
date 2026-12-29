using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class DisplayGameErrorTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140DisplayGameErrorOrder()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var bytes = new byte[]
            {
                48, 0, 0, 0,             // Error Code
                0xC0,                    // bit 7 and bit 6
                0xD2, 4, 0, 0,           // Spell Failed Id = 1234
                0x2E, 0x16, 0, 0         // CurrencyId = 5678
            };
            var packet = new Packet(bytes, 0x25A0, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            MiscellaneousParsers.HandleDisplayGameError(packet);

            Assert.That(packet.Position, Is.EqualTo(13));
            Assert.That(writer.ToString(), Does.Contain("Error Code: 48"));
            Assert.That(writer.ToString(), Does.Contain("Spell Failed Id: 1234"));
            Assert.That(writer.ToString(), Does.Contain("CurrencyId: 5678"));
        }
    }
}
