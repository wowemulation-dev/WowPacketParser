using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class PetStableListTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140PetStableListLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var bytes = new byte[]
            {
                0, 0,                   // zero-mask packed GUID
                1, 0, 0, 0,             // count
                0xAA,                   // stable type
                1, 0, 0, 0,
                2, 0, 0, 0,
                3, 0, 0, 0,
                4, 0, 0, 0,
                5, 6, 7,                // three bytes
                3,                      // name length
                (byte)'C', (byte)'a', (byte)'t'
            };
            var packet = new Packet(bytes, 0x2597, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            PetHandler.HandlePetStableList(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(writer.ToString(), Does.Contain("Count: 1"));
            Assert.That(writer.ToString(), Does.Contain("Name Length: 3"));
        }
    }
}
