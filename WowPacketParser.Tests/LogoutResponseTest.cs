using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class LogoutResponseTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase((byte)0x01, "False")]
        [TestCase((byte)0x80, "True")]
        public void TestClassic1140LogoutInstantUsesBit7(byte flag, string expected)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var packet = new Packet(new byte[] { 1, 0, 0, 0, flag }, 0x267A, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            SessionHandler.HandlePlayerLogoutResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(5));
            Assert.That(writer.ToString(), Does.Contain($"Instant: {expected}"));
        }
    }
}
