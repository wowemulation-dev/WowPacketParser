using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class ItemRefundResultTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [Test]
        public void TestClassic1140ItemRefundResultLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var bytes = new byte[92];
            // zero-mask packed GUID
            bytes[2] = 0x11;            // leading byte
            bytes[3] = 0x80;            // refund flag
            bytes[4] = 100;             // Paid Money low byte
            var packet = new Packet(bytes, 0x259D, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            ItemHandler.HandleItemRefundResult434(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
            Assert.That(writer.ToString(), Does.Contain("Paid Money: 100"));
        }
    }
}
