using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ActivePlayerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V1_15_4_56738.ActivePlayerData;
using Handler = WowPacketParserModule.V4_4_0_54481.UpdateFields.V1_15_4_56738.UpdateFieldHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields1154Test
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
                {
                    _bytes.Add(_current);
                    _current = 0;
                    _bit = 0;
                }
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

        private static byte[] U32(uint value) => BitConverter.GetBytes(value);
        private static byte[] U64(ulong value) => BitConverter.GetBytes(value);

        [Test]
        public void TestActivePlayerUpdate1154MaskLayout()
        {
            // changesMask words: 3 (Field_1261), 12 (BankBagSlotFlags/QuestCompleted),
            // 42 (GlyphSlots), 43 (Glyphs/Field_4348).
            var word3 = (1u << 6) | (1u << 21); // bit 102 outer block, bit 117 Field_1261

            var word12 = 1u << 17; // bit 401 outer BankBagSlotFlags
            for (var bit = 18; bit <= 23; ++bit)
                word12 |= 1u << bit; // bits 402..407 BankBagSlotFlags[0..5]
            word12 |= 1u << 24; // bit 408 outer QuestCompleted
            word12 |= 1u << 25; // bit 409 QuestCompleted[0]

            var word42 = 1u << 25; // bit 1369 outer GlyphSlots/Glyphs
            for (var bit = 26; bit <= 31; ++bit)
                word42 |= 1u << bit; // bits 1370..1375 GlyphSlots[0..5]

            var word43 = 0u;
            for (var bit = 0; bit <= 5; ++bit)
                word43 |= 1u << bit; // bits 1376..1381 Glyphs[0..5]
            word43 |= 1u << 6; // bit 1382 outer Field_4348
            word43 |= 1u << 7; // bit 1383 Field_4348[0]

            var header = new List<byte>();
            header.AddRange(U32((1u << 3) | (1u << 12))); // maskMask words 3 and 12
            var bits = new BitWriter();
            bits.WriteBits((1u << 10) | (1u << 11), 12); // maskMask words 42 and 43
            bits.WriteBits(word3, 32);
            bits.WriteBits(word12, 32);
            bits.WriteBits(word42, 32);
            bits.WriteBits(word43, 32);
            header.AddRange(bits.ToArray());

            var fields = new List<byte>();
            fields.Add(0x42); // Field_1261
            fields.Add(0x00); // ResetBitReader + HasPetStable bit
            for (var i = 0; i < 6; ++i)
                fields.AddRange(U32((uint)(0xA0 + i))); // BankBagSlotFlags
            fields.AddRange(U64(0x1122334455667788ul)); // QuestCompleted[0]
            for (var i = 0; i < 6; ++i)
            {
                fields.AddRange(U32((uint)(0xB0 + i))); // GlyphSlots
                fields.AddRange(U32((uint)(0xC0 + i))); // Glyphs
            }
            fields.AddRange(U64(0xD0D0D0D0D0D0D0D0ul)); // Field_4348[0]

            var bytes = new List<byte>(header);
            bytes.AddRange(fields);
            var bytesArray = bytes.ToArray();
            var packet = NewPacket(bytesArray);
            var data = (ActivePlayerData)new Handler().ReadUpdateActivePlayerData(packet);

            Assert.That(data.Field_1261, Is.EqualTo(0x42));
            Assert.That(data.BankBagSlotFlags.Length, Is.EqualTo(6));
            for (var i = 0; i < 6; ++i)
                Assert.That(data.BankBagSlotFlags[i], Is.EqualTo((uint)(0xA0 + i)));
            Assert.That(data.QuestCompleted[0], Is.EqualTo(0x1122334455667788ul));
            Assert.That(data.GlyphSlots.Length, Is.EqualTo(6));
            Assert.That(data.Glyphs.Length, Is.EqualTo(6));
            for (var i = 0; i < 6; ++i)
            {
                Assert.That(data.GlyphSlots[i], Is.EqualTo((uint)(0xB0 + i)));
                Assert.That(data.Glyphs[i], Is.EqualTo((uint)(0xC0 + i)));
            }
            Assert.That(data.Field_4348[0], Is.EqualTo(0xD0D0D0D0D0D0D0D0ul));
            Assert.That(packet.Position, Is.EqualTo(bytesArray.Length));
        }
    }
}
