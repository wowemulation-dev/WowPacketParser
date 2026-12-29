using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class PetModeTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140PetModeUsesPackedGuidAndTrailingValues()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var packet = new Packet(new byte[] { 0, 0, 0x34, 0x12, 0x56 }, 0x258C, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            PetHandler.HandlePetMode(packet);

            Assert.That(packet.Position, Is.EqualTo(5));
            Assert.That(writer.ToString(), Does.Contain("Unk UInt16: 4660"));
            Assert.That(writer.ToString(), Does.Contain("Unk Byte: 86"));
        }
    }
}
