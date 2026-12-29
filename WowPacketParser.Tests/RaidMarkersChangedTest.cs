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
    public class RaidMarkersChangedTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase((byte)0x00)]
        [TestCase((byte)0x10)]
        [TestCase((byte)0x20)]
        public void TestClassic1140RaidMarkersChangedLayout(byte countByte)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var bytes = new List<byte> { 1 };
            bytes.AddRange(BitConverter.GetBytes(2u));
            bytes.Add(countByte);
            var count = countByte >> 4;
            for (var i = 0; i < count; ++i)
            {
                bytes.AddRange(new byte[] { 0, 0 }); // packed GUID
                bytes.AddRange(new byte[16]); // four u32 values
            }

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x25A3, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            GroupHandler.HandleRaidMarkersChanged(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
