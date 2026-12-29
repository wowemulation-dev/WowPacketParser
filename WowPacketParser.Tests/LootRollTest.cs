using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class LootRollTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildRollPacket()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[] { 0, 0 }); // packed GUID 1
            bytes.AddRange(new byte[] { 0, 0 }); // packed GUID 2
            bytes.AddRange(BitConverter.GetBytes(7u)); // slot
            bytes.Add(0x01); // byte
            bytes.Add(0x02); // packed byte
            bytes.AddRange(new byte[12]); // three u32 values
            bytes.Add(0x80); // item flags, extra branch set
            bytes.Add(0x04); // item data count = 1
            bytes.AddRange(new byte[4]); // item data u32
            bytes.Add(0x00); // item data byte
            bytes.Add(0x00); // extra byte
            bytes.AddRange(BitConverter.GetBytes(1u)); // extra count
            bytes.AddRange(new byte[4]); // extra u32
            bytes.AddRange(new byte[4]); // trailing u32
            bytes.Add(0x00); // trailing byte
            bytes.Add(0x00); // trailing byte
            bytes.Add(0x80); // final bit-7 boolean
            return bytes.ToArray();
        }

        [Test]
        public void TestClassic1140LootRollLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var bytes = BuildRollPacket();
            var writer = new StringBuilder();
            var packet = new Packet(bytes, 0x2616, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            LootHandler.HandleLootRollResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestClassic1140LootRollWonLayout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var bytes = BuildRollPacket();
            var writer = new StringBuilder();
            var packet = new Packet(bytes, 0x261A, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            LootHandler.HandleLootWon(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
