using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using Handler = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_5_61815.UpdateFieldHandler;
using ActivePlayer = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_5_61815.ActivePlayerData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields345Test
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

        private static byte[] I32(int value) => BitConverter.GetBytes(value);

        [Test]
        public void TestClassicEra345BoundsRouteTo345Handler()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V3_4_5_61815, ClientVersionBuild.V3_4_5_62824,
                ClientVersionBuild.V3_4_5_63697
            })
            {
                ClientVersion.SetVersion(build);
                UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V3_4_0_45166);
                Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
            }
        }

        [Test]
        public void TestActivePlayerUpdate345Field17B8()
        {
            var bits = new BitWriter();
            bits.WriteBits(1u << 4, 14); // mask word 4 present
            bits.WriteBits(1u << 5, 32); // bit 133 = Field_17B8

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(I32(0x11223344));
            var packet = NewPacket(bytes.ToArray());
            var data = (ActivePlayer)new Handler().ReadUpdateActivePlayerData(packet);

            Assert.That(data.Field_17B8, Is.EqualTo(0x11223344));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
