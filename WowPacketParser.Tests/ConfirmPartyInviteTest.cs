using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParserModule.V1_14_3_49821.Parsers;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class ConfirmPartyInviteTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        [TestCase(ClientVersionBuild.V1_14_3_43154)]
        [TestCase(ClientVersionBuild.V1_14_3_49821)]
        public void TestClassic1143ConfirmPartyInviteLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[] { 0, 0 }); // packed Guid 1
            bytes.AddRange(new byte[] { 0, 0 }); // packed Guid 2

            bytes.AddRange(BitConverter.GetBytes(1u)); // count 1
            bytes.AddRange(BitConverter.GetBytes(1u)); // count 2
            bytes.AddRange(BitConverter.GetBytes(1u)); // count 3
            bytes.AddRange(BitConverter.GetBytes(7u)); // value 1
            bytes.AddRange(BitConverter.GetBytes(8u)); // value 2
            bytes.AddRange(BitConverter.GetBytes(9UL)); // value 3

            bytes.AddRange(BitConverter.GetBytes(10UL)); // u64
            bytes.Add(11); // byte
            bytes.AddRange(BitConverter.GetBytes(12u)); // u32 1
            bytes.AddRange(BitConverter.GetBytes(13u)); // u32 2
            bytes.AddRange(BitConverter.GetBytes(14u)); // u32 3

            bytes.Add(0x01); // name length high byte: (1 << 1) = 2
            bytes.Add(0x00); // name length low bit + three flag bits

            bytes.Add(0x00); // sub-block B length high byte: 0
            bytes.Add(0x80); // sub-block B length low bit = 1
            bytes.AddRange(new byte[] { 0, 0 }); // packed Guid
            bytes.AddRange(BitConverter.GetBytes(15u)); // u32
            bytes.AddRange(BitConverter.GetBytes(16UL)); // u64
            bytes.Add(17); // byte
            bytes.Add((byte)'c'); // sub-block B name
            bytes.Add((byte)'a'); // outer name
            bytes.Add((byte)'b');

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x2810, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            GroupHandler.HandleConfirmPartyInvite(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Name: ab"));
        }

        [TestCase(ClientVersionBuild.V1_14_3_43154)]
        [TestCase(ClientVersionBuild.V1_14_3_49821)]
        public void TestClassic1143DamageCalcLogLayout(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[] { 0, 0 }); // packed Guid 1
            bytes.AddRange(new byte[] { 0, 0 }); // packed Guid 2
            bytes.AddRange(BitConverter.GetBytes(1u)); // u32 1
            bytes.AddRange(BitConverter.GetBytes(2u)); // u32 2
            bytes.AddRange(BitConverter.GetBytes(1u)); // count
            bytes.Add(0x10); // name length = 2 (bits 7..3)
            bytes.AddRange(BitConverter.GetBytes(3u)); // u32 3
            bytes.AddRange(BitConverter.GetBytes(4u)); // u32 4
            bytes.AddRange(BitConverter.GetBytes(5u)); // u32 5
            bytes.Add((byte)'a');
            bytes.Add((byte)'b');

            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x27C3, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");

            CombatLogHandler.HandleDamageCalcLog(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Name: ab"));
        }
    }
}
