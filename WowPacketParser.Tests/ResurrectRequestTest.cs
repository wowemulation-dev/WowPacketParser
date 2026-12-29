using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class ResurrectRequestTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140ResurrectRequestLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var bytes = new byte[]
            {
                0, 0,                   // zero-mask packed GUID
                1, 0, 0, 0,
                2, 0, 0, 0,
                3, 0, 0, 0,
                0,                      // length high byte
                0x78,                   // length 3, bits 4 and 3 set
                (byte)'a', (byte)'b', (byte)'c'
            };
            var packet = new Packet(bytes, 0x257E, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            MiscellaneousParsers.HandleResurrectRequest(packet);

            Assert.That(packet.Position, Is.EqualTo(19));
            Assert.That(writer.ToString(), Does.Contain("Name Length: 3"));
        }
    }
}
