using NUnit.Framework;
using System;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class LootMoneyNotifyTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase((byte)0x01, "False")]
        [TestCase((byte)0x80, "True")]
        public void TestClassic1140LootMoneyNotifyLayout(byte flag, string expected)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var writer = new StringBuilder();
            var bytes = new byte[17];
            bytes[8] = 1;
            bytes[16] = flag;
            var packet = new Packet(bytes, 0x2614, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            LootHandler.HandleLootMoneyNotify(packet);

            Assert.That(packet.Position, Is.EqualTo(17));
            Assert.That(writer.ToString(), Does.Contain($"Solo Loot: {expected}"));
        }
    }
}
