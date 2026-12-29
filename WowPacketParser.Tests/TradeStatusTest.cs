using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class TradeStatusTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140TradeStatusStatus1ReadsTwoPackedGuids()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var packet = new Packet(new byte[] { 0x04, 0, 0, 0, 0 }, 0x2582, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            TradeHandler.HandleTradeStatus434(packet);

            Assert.That(packet.Position, Is.EqualTo(5));
        }

        [Test]
        public void TestClassic1140TradeStatusStatus24ReadsTwoUInt32()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var packet = new Packet(new byte[] { 0x60, 1, 0, 0, 0, 2, 0, 0, 0 }, 0x2582, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            TradeHandler.HandleTradeStatus434(packet);

            Assert.That(packet.Position, Is.EqualTo(9));
        }
    }
}
