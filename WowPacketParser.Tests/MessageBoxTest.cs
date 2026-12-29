using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class MessageBoxTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140MessageBoxLengthPrefixedData()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var packet = new Packet(new byte[] { 4, 0, 0, 0, 1, 2, 3, 4 }, 0x2576, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            MiscellaneousParsers.HandleMessageBox(packet);

            Assert.That(packet.Position, Is.EqualTo(8));
            Assert.That(writer.ToString(), Does.Contain("Length: 4"));
        }
    }
}
