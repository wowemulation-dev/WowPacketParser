using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using PlayerData1156 = WowPacketParserModule.V4_4_0_54481.UpdateFields.V1_15_6_58797.PlayerData;
using Handler1156 = WowPacketParserModule.V4_4_0_54481.UpdateFields.V1_15_6_58797.UpdateFieldHandler;
using PlayerData1157 = WowPacketParserModule.V4_4_0_54481.UpdateFields.V1_15_7_60000.PlayerData;
using Handler1157 = WowPacketParserModule.V4_4_0_54481.UpdateFields.V1_15_7_60000.UpdateFieldHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields1156Test
    {
        private sealed class BitWriter
        {
            private readonly List<byte> _bytes = new List<byte>();
            private int _bit;
            private byte _current;

            public void WriteBits(uint value, int count)
            {
                for (var i = count - 1; i >= 0; --i)
                {
                    if (((value >> i) & 1) != 0)
                        _current |= (byte)(1 << (7 - _bit));
                    if (++_bit == 8)
                    {
                        _bytes.Add(_current);
                        _current = 0;
                        _bit = 0;
                    }
                }
            }

            public byte[] ToArray()
            {
                if (_bit != 0)
                    _bytes.Add(_current);
                return _bytes.ToArray();
            }
        }

        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet NewPacket(byte[] bytes)
        {
            return new Packet(bytes, 0, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static byte[] BuildPlayerFlagsUpdate()
        {
            // 5-bit maskMask with word 0 present, word 0 has outer bit 0 and PlayerFlags bit 9.
            var bits = new BitWriter();
            bits.WriteBits(1u, 5);
            bits.WriteBits((1u << 0) | (1u << 9), 32);
            bits.WriteBits(0, 1); // noQuestLogChangesMask bit
            var header = bits.ToArray();
            var fields = BitConverter.GetBytes(0x12345678u);
            var bytes = new List<byte>(header);
            bytes.AddRange(fields);
            return bytes.ToArray();
        }

        [Test]
        public void TestPlayerUpdate1156MaskLayout()
        {
            var bytes = BuildPlayerFlagsUpdate();
            var packet = NewPacket(bytes);
            var data = (PlayerData1156)new Handler1156().ReadUpdatePlayerData(packet);
            Assert.That(data.PlayerFlags, Is.EqualTo(0x12345678u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestPlayerUpdate1157MaskLayout()
        {
            var bytes = BuildPlayerFlagsUpdate();
            var packet = NewPacket(bytes);
            var data = (PlayerData1157)new Handler1157().ReadUpdatePlayerData(packet);
            Assert.That(data.PlayerFlags, Is.EqualTo(0x12345678u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
