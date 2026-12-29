using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using ActivePlayerLate = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_3_55221.ActivePlayerData;
using HandlerLate = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_3_55221.UpdateFieldHandler;
using HandlerLower = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_3_51666.UpdateFieldHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields343Test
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
        private static byte[] U64(ulong value) => BitConverter.GetBytes(value);

        [Test]
        public void TestClassicEra343LowerBoundsRouteTo343Handler()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V3_4_3_51666, ClientVersionBuild.V3_4_3_54261,
                ClientVersionBuild.V3_4_3_54948, ClientVersionBuild.V3_4_3_55161
            })
            {
                ClientVersion.SetVersion(build);
                UpdateFields.LoadUFHandlers(typeof(HandlerLower).Assembly, ClientVersionBuild.V3_4_0_45166);
                Assert.That(UpdateFields.GetHandler(), Is.TypeOf<HandlerLower>());
            }
        }

        [Test]
        public void TestClassicEra343LateBoundsRouteTo55221Handler()
        {
            foreach (var build in new[]
            {
                ClientVersionBuild.V3_4_3_55221, ClientVersionBuild.V3_4_3_56514,
                ClientVersionBuild.V3_4_3_58936
            })
            {
                ClientVersion.SetVersion(build);
                UpdateFields.LoadUFHandlers(typeof(HandlerLower).Assembly, ClientVersionBuild.V3_4_0_45166);
                Assert.That(UpdateFields.GetHandler(), Is.TypeOf<HandlerLate>());
            }
        }

        [Test]
        public void TestActivePlayerUpdate343LateQuestCompleted960()
        {
            var rawWord19 = 1u << 28; // outer QuestCompleted bit 636
            var rawWord49 = 1u << 28; // inner bit 1596 => index 959
            var bits = new BitWriter();
            bits.WriteBits(1u << (49 - 32), 19); // mask words 19 and 49 present
            bits.WriteBits(rawWord19, 32);
            bits.WriteBits(rawWord49, 32);

            var bytes = Concat(U32(1u << 19), bits.ToArray(), U64(0x1122334455667788ul));
            var packet = NewPacket(bytes);
            var data = (ActivePlayerLate)new HandlerLate().ReadUpdateActivePlayerData(packet);

            Assert.That(data.QuestCompleted.Length, Is.EqualTo(960));
            Assert.That(data.QuestCompleted[959], Is.EqualTo(0x1122334455667788ul));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestActivePlayerUpdate343LateGlyphTail()
        {
            var rawWord49 = (1u << 29) | (1u << 30); // glyph outer 1597, GlyphSlots[0] 1598
            var rawWord50 = 1u << 4; // Glyphs[0] 1604
            var bits = new BitWriter();
            bits.WriteBits((1u << (49 - 32)) | (1u << (50 - 32)), 19);
            bits.WriteBits(rawWord49, 32);
            bits.WriteBits(rawWord50, 32);

            var bytes = Concat(U32(0u), bits.ToArray(), U32(0xAABBCCDD), U32(0x11223344));
            var packet = NewPacket(bytes);
            var data = (ActivePlayerLate)new HandlerLate().ReadUpdateActivePlayerData(packet);

            Assert.That(data.GlyphSlots[0], Is.EqualTo(0xAABBCCDDu));
            Assert.That(data.Glyphs[0], Is.EqualTo(0x11223344u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
