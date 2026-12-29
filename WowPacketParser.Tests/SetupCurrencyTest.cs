using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class SetupCurrencyTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140SetupCurrencyLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var bytes = new byte[]
            {
                1, 0, 0, 0,             // count
                1, 0, 0, 0,
                2, 0, 0, 0,
                0xFF,                   // flags bits 7 through 3, low bits 7
                0x40,                   // top bits contribute 1
                3, 0, 0, 0,
                4, 0, 0, 0,
                5, 0, 0, 0,
                6, 0, 0, 0,
                7, 0, 0, 0
            };
            var packet = new Packet(bytes, 0x2573, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            CharacterHandler.HandleInitCurrency434(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(writer.ToString(), Does.Contain("Count: 1"));
            Assert.That(writer.ToString(), Does.Contain("Flags Combined: 29"));
        }
    }
}
