using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using Handler = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_0_45166.UpdateFieldHandler;
using PlayerData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_0_45166.PlayerData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields340Test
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

            public void AlignByte()
            {
                if (_bit == 0)
                    return;
                _bytes.Add(_current);
                _current = 0;
                _bit = 0;
            }

            public byte[] ToArray()
            {
                AlignByte();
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

        private static byte[] Concat(byte[] first, params byte[][] parts)
        {
            var result = new List<byte>(first);
            foreach (var part in parts)
                result.AddRange(part);
            return result.ToArray();
        }

        private static byte[] U32(uint value) => BitConverter.GetBytes(value);

        [Test]
        public void TestDragonflight340BoundsRouteTo340Handler()
        {
            foreach (var build in new[] { ClientVersionBuild.V3_4_0_45327, ClientVersionBuild.V3_4_0_47168 })
            {
                ClientVersion.SetVersion(build);
                UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V3_4_0_45166);
                Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
            }
        }

        [Test]
        public void TestPlayerUpdate340MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1u, 3); // mask word 0 present
            bits.WriteBits((1u << 0) | (1u << 6) | (1u << 23), 32);

            var bytes = Concat(bits.ToArray(), U32(0x11223344), U32(0x55667788));
            var packet = NewPacket(bytes);
            var data = (PlayerData)new Handler().ReadUpdatePlayerData(packet);

            Assert.That(data.PlayerFlags, Is.EqualTo(0x11223344u));
            Assert.That(data.CurrentSpecID, Is.EqualTo(0x55667788u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
