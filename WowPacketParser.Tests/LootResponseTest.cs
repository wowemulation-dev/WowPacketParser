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
    public class LootResponseTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void TestClassic1140LootResponseLayout(bool withEntries)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[] { 0, 0 }); // packed GUID 1
            bytes.AddRange(new byte[] { 0, 0 }); // packed GUID 2
            bytes.AddRange(new byte[] { 1, 2, 3, 4 }); // leading bytes
            bytes.AddRange(BitConverter.GetBytes(5u)); // leading u32
            bytes.AddRange(BitConverter.GetBytes(withEntries ? 1u : 0u)); // item count
            bytes.AddRange(BitConverter.GetBytes(withEntries ? 1u : 0u)); // currency count
            bytes.Add(0x00); // flags byte

            if (withEntries)
            {
                // Nested item entry with one item-data value and the extra branch.
                bytes.Add(0x00); // packed byte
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

                bytes.AddRange(new byte[8]); // currency u32 + u32
                bytes.Add(0x00); // currency byte
                bytes.Add(0x00); // currency byte
            }

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x260C, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            LootHandler.HandleLootResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
