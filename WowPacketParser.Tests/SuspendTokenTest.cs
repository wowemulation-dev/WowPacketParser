using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class SuspendTokenTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase((byte)0x40, "1")]
        [TestCase((byte)0x80, "2")]
        [TestCase((byte)0xC0, "3")]
        public void TestClassic1140SuspendTokenReasonUsesTwoBits(byte flags, string expected)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var packet = new Packet(new byte[] { 1, 0, 0, 0, flags }, 0x25A7, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            MiscellaneousParsers.HandleSuspendTokenResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(5));
            Assert.That(writer.ToString(), Does.Contain($"Reason: {expected}"));
        }
    }
}
