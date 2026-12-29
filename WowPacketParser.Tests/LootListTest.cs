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
    public class LootListTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase((byte)0x00)]
        [TestCase((byte)0x80)]
        [TestCase((byte)0x40)]
        [TestCase((byte)0xC0)]
        public void TestClassic1140LootListConditionalGuids(byte flags)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_0_40347);

            var bytes = new List<byte> { 0, 0, 0, 0, flags };
            if ((flags & 0x80) != 0)
                bytes.AddRange(new byte[] { 0, 0 });
            if ((flags & 0x40) != 0)
                bytes.AddRange(new byte[] { 0, 0 });

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x2736, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            LootHandler.Handle(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
