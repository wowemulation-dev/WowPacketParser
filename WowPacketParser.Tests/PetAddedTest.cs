using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class PetAddedTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140PetAddedLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var bytes = new byte[]
            {
                1, 0, 0, 0,
                2, 0, 0, 0,
                3, 0, 0, 0,
                4, 0, 0, 0,
                5, 0, 0, 0,
                0xAB,
                3,
                (byte)'P', (byte)'e', (byte)'t'
            };
            var packet = new Packet(bytes, 0x2596, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            PetHandler.HandlePetAdded(packet);

            Assert.That(packet.Position, Is.EqualTo(25));
            Assert.That(writer.ToString(), Does.Contain("Pet Name: Pet"));
        }
    }
}
