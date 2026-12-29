using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using ActivePlayerData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_15_0_52146.ActivePlayerData;
using PlayerData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_15_0_52146.PlayerData;
using Handler = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_15_0_52146.UpdateFieldHandler;

namespace WowPacketParser.Tests
{
    // 1.15.0 ActivePlayer update-field tail layout, proven against shipped binaries
    // 1.15.0.52146 (root [addr]) and 1.15.0.52610 (root [addr]):
    // PvpInfo guard 607 with NINE entries 608..616; NoReagentCostMask 617/618..621;
    // ProfessionSkillLine 622/623,624; BagSlotFlags 625/626..629; BankBagSlotFlags 630/631..636 (six);
    // QuestCompleted 637/638..1512; GlyphSlots+Glyphs 1513/1514..1519+1520..1525.
    [TestFixture]
    public class UpdateFields1150Test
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
        private static byte[] I32(int value) => BitConverter.GetBytes(value);
        private static byte[] U64(ulong value) => BitConverter.GetBytes(value);

        [Test]
        public void TestActivePlayerUpdate1150TailMaskLayout()
        {
            // changesMask word 18 (bits 576..607): bit 31 = PvpInfo outer guard 607.
            var word18 = 1u << 31;

            // changesMask word 19 (bits 608..639):
            //   bits 0..8   = PvpInfo entries 608..616 (nine)
            //   bit 9       = NoReagentCostMask guard 617, bits 10..13 = entries 618..621
            //   bit 14      = ProfessionSkillLine guard 622, bits 15..16 = entries 623,624
            //   bit 17      = BagSlotFlags guard 625, bits 18..21 = entries 626..629
            //   bit 22      = BankBagSlotFlags guard 630, bits 23..28 = entries 631..636 (six)
            //   bit 29      = QuestCompleted guard 637, bit 30 = entry 638
            var word19 = 0x7FFFFFFFu;

            // changesMask word 47 (bits 1504..1535):
            //   bit 9 = GlyphSlots/Glyphs guard 1513, bits 10..15 = GlyphSlots 1514..1519,
            //   bits 16..21 = Glyphs 1520..1525
            var word47 = 0x3FFE00u;

            var header = new List<byte>();
            header.AddRange(U32((1u << 18) | (1u << 19))); // maskMask word 0: changesMask words 18, 19
            var bits = new BitWriter();
            bits.WriteBits(1u << 15, 16); // maskMask word 1 bit 15: changesMask word 47
            bits.WriteBits(word18, 32);
            bits.WriteBits(word19, 32);
            bits.WriteBits(word47, 32);
            bits.AlignByte();
            header.AddRange(bits.ToArray());

            var fields = new List<byte>();
            // Field read order follows the handler code order (matches the binary tail order):
            // NoReagentCostMask, ProfessionSkillLine, BagSlotFlags, BankBagSlotFlags, QuestCompleted,
            // GlyphSlots+Glyphs, and PvpInfo last.
            for (var i = 0; i < 4; ++i)
                fields.AddRange(U32((uint)(0xD0 + i))); // NoReagentCostMask
            for (var i = 0; i < 2; ++i)
                fields.AddRange(I32(0xE0 + i)); // ProfessionSkillLine
            for (var i = 0; i < 4; ++i)
                fields.AddRange(U32((uint)(0x90 + i))); // BagSlotFlags
            for (var i = 0; i < 6; ++i)
                fields.AddRange(U32((uint)(0xA0 + i))); // BankBagSlotFlags (six entries in the binary)
            fields.AddRange(U64(0x1122334455667788ul)); // QuestCompleted[0]
            for (var i = 0; i < 6; ++i)
            {
                fields.AddRange(U32((uint)(0xB0 + i))); // GlyphSlots (interleaved per loop iteration)
                fields.AddRange(U32((uint)(0xC0 + i))); // Glyphs
            }
            // PvpInfo[0..8]: nine empty nested update objects (19-bit zero mask + byte align = 3 bytes each).
            for (var i = 0; i < 9; ++i)
                fields.AddRange(new byte[] { 0x00, 0x00, 0x00 });

            var bytes = Concat(header.ToArray(), fields.ToArray());
            var packet = NewPacket(bytes);
            var data = (ActivePlayerData)new Handler().ReadUpdateActivePlayerData(packet);

            Assert.That(data.PvpInfo.Length, Is.EqualTo(9));
            for (var i = 0; i < 9; ++i)
                Assert.That(data.PvpInfo[i], Is.Not.Null, $"PvpInfo[{i}]");
            for (var i = 0; i < 4; ++i)
                Assert.That(data.NoReagentCostMask[i], Is.EqualTo((uint)(0xD0 + i)));
            for (var i = 0; i < 2; ++i)
                Assert.That(data.ProfessionSkillLine[i], Is.EqualTo(0xE0 + i));
            for (var i = 0; i < 4; ++i)
                Assert.That(data.BagSlotFlags[i], Is.EqualTo((uint)(0x90 + i)));
            for (var i = 0; i < 6; ++i)
                Assert.That(data.BankBagSlotFlags[i], Is.EqualTo((uint)(0xA0 + i)));
            Assert.That(data.BankBagSlotFlags[6], Is.Null, "BankBagSlotFlags has six entries in the 1.15.0 binary");
            Assert.That(data.QuestCompleted[0], Is.EqualTo(0x1122334455667788ul));
            for (var i = 0; i < 6; ++i)
            {
                Assert.That(data.GlyphSlots[i], Is.EqualTo((uint)(0xB0 + i)));
                Assert.That(data.Glyphs[i], Is.EqualTo((uint)(0xC0 + i)));
            }
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestPlayerUpdate1150Bit33To36Layout()
        {
            // 1.15.0 Player update layout proven at both bounds (52146 root
            // [addr] / 52610 root [addr]): bits 33..36 are four
            // sections WPP did not model, shifting the five array sections +5
            // (PartyType 37/38,39; QuestLog 40/41..65; VisibleItems 66/67..85;
            // AvgItemLevel 86/87..92; Field_3120 93/94..112).
            // maskMask (4 bits): changesMask words 1,2,3 present.
            // word1 (bits 32..63): 33 Field_13C, 34 Field_140, 36 Field_1A0,
            //   37 PartyType guard + 38,39, 40 QuestLog guard + 41..63
            //   (bit 35 deliberately clear).
            // word2 (bits 64..95): QuestLog 64,65; 66 VisibleItems guard +
            //   67..85; 86 AvgItemLevel guard + 87..92; 93 Field_3120 guard +
            //   94,95.
            // word3 (bits 96..127): Field_3120 96..112.
            var bits = new BitWriter();
            bits.WriteBits(0b1110, 4);       // maskMask: words 1,2,3 (bit 0 = word 0 absent)
            bits.WriteBits(0xFFFFFFF6u, 32); // word1: all except bits 0 (32) and 3 (35)
            bits.WriteBits(0xFFFFFFFFu, 32); // word2
            bits.WriteBits(0x1FFFFu, 32);    // word3: Field_3120 entries 96..112
            bits.WriteBits(0, 1);            // noQuestLogChangesMask = 0 (update path)
            bits.AlignByte();
            var header = bits.ToArray();

            var fields = new List<byte>();
            // bit 33: Field_13C uint32
            fields.AddRange(U32(0x13C));
            // bit 34: Field_140 = 2 floats + uint32 count + count x (u32, float, u32, u32, byte)
            fields.AddRange(I32(BitConverter.SingleToInt32Bits(1.5f)));
            fields.AddRange(I32(BitConverter.SingleToInt32Bits(-2.25f)));
            fields.AddRange(U32(2)); // count = 2
            fields.AddRange(U32(0xAA));
            fields.AddRange(I32(BitConverter.SingleToInt32Bits(3.5f)));
            fields.AddRange(U32(0xBB));
            fields.AddRange(U32(0xCC));
            fields.Add(0x80); // flag byte (binary stores bit 7)
            fields.AddRange(U32(0xDD));
            fields.AddRange(I32(BitConverter.SingleToInt32Bits(4.5f)));
            fields.AddRange(U32(0xEE));
            fields.AddRange(U32(0xFF));
            fields.Add(0x00);
            // bit 36: 5-bit mask 0b10011 (bits 0,1,4 set) -> three uint32 entries.
            // The 5 mask bits occupy one byte (remaining 3 bits discarded by the
            // next byte-aligned read); entries follow byte-aligned.
            var maskBits = new BitWriter();
            maskBits.WriteBits(0b10011u, 5);
            fields.AddRange(maskBits.ToArray());
            fields.AddRange(U32(0x11)); // entry bit 0 (binary reads and discards; wire value recorded)
            fields.AddRange(U32(0x22)); // entry bit 1
            fields.AddRange(U32(0x44)); // entry bit 4
            // bit 37 guard: PartyType entries 38,39
            fields.Add(0x01);
            fields.Add(0x02);
            // bit 40 guard: QuestLog entries 41..65 - 25 empty nested objects.
            // Each entry reads a 1-bit maskMask then returns; the next entry's
            // ResetBitReader consumes the rest of the byte, so each empty entry
            // costs exactly one byte.
            fields.AddRange(new byte[25]);
            // bit 66 guard: VisibleItems entries 67..85 - 19 empty nested objects
            // (4-bit changesMask each, same one-byte-per-entry accounting).
            fields.AddRange(new byte[19]);
            // bit 86 guard: AvgItemLevel entries 87..92
            for (var i = 0; i < 6; ++i)
                fields.AddRange(I32(BitConverter.SingleToInt32Bits(10.5f + i)));
            // bit 93 guard: Field_3120 entries 94..112
            for (var i = 0; i < 19; ++i)
                fields.AddRange(U32((uint)(0x3120 + i)));

            var bytes = Concat(header, fields.ToArray());
            var packet = NewPacket(bytes);
            var data = (PlayerData)new Handler().ReadUpdatePlayerData(packet);

            Assert.That(data.Field_13C, Is.EqualTo(0x13C));
            Assert.That(data.Field_140, Is.Not.Null);
            Assert.That(data.Field_140.Float0, Is.EqualTo(1.5f));
            Assert.That(data.Field_140.Float1, Is.EqualTo(-2.25f));
            Assert.That(data.Field_140.Count, Is.EqualTo(2u));
            Assert.That(data.Field_140.Elements.Count, Is.EqualTo(2));
            Assert.That(data.Field_140.Elements[0].Value0, Is.EqualTo(0xAAu));
            Assert.That(data.Field_140.Elements[0].Value1, Is.EqualTo(3.5f));
            Assert.That(data.Field_140.Elements[0].Value2, Is.EqualTo(0xBBu));
            Assert.That(data.Field_140.Elements[0].Value3, Is.EqualTo(0xCCu));
            Assert.That(data.Field_140.Elements[0].Flag, Is.EqualTo((byte)0x80));
            Assert.That(data.Field_140.Elements[1].Value0, Is.EqualTo(0xDDu));
            Assert.That(data.Field_140.Elements[1].Flag, Is.EqualTo((byte)0x00));
            Assert.That(data.Field_1A0Mask, Is.EqualTo(0b10011u));
            Assert.That(data.Field_1A0Entries[0], Is.EqualTo(0x11u));
            Assert.That(data.Field_1A0Entries[1], Is.EqualTo(0x22u));
            Assert.That(data.Field_1A0Entries[2], Is.Null);
            Assert.That(data.Field_1A0Entries[3], Is.Null);
            Assert.That(data.Field_1A0Entries[4], Is.EqualTo(0x44u));
            Assert.That(data.PartyType[0], Is.EqualTo((byte)1));
            Assert.That(data.PartyType[1], Is.EqualTo((byte)2));
            for (var i = 0; i < 25; ++i)
                Assert.That(data.QuestLog[i], Is.Not.Null, $"QuestLog entry {i}");
            for (var i = 0; i < 19; ++i)
                Assert.That(data.VisibleItems[i], Is.Not.Null, $"VisibleItems entry {i}");
            for (var i = 0; i < 6; ++i)
                Assert.That(data.AvgItemLevel[i], Is.EqualTo(10.5f + i));
            for (var i = 0; i < 19; ++i)
                Assert.That(data.Field_3120[i], Is.EqualTo((uint)(0x3120 + i)));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestPlayerUpdate1150Bit35Throws()
        {
            // Bit 35 (Field_198, reader [addr]) has a runtime-dependent
            // wire path and unknown block semantics - the handler must throw
            // rather than mis-parse. Only changesMask[35] set (word 1 present).
            var bits = new BitWriter();
            bits.WriteBits(0b0010, 4);   // maskMask: word 1 only
            bits.WriteBits(0x8u, 32);    // word1: bit 3 = changesMask[35] only
            bits.WriteBits(0, 1);        // noQuestLogChangesMask
            bits.AlignByte();

            var packet = NewPacket(bits.ToArray());
            Assert.Throws<NotSupportedException>(() => new Handler().ReadUpdatePlayerData(packet));
        }

        [Test]
        public void TestClassicEra1150BuildsUse1150UpdateFieldHandler()
        {
            // SetVersion may reset the handler dictionaries; load handlers after each version switch.
            ClientVersion.SetVersion(ClientVersionBuild.V1_15_0_52610);
            UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V3_4_0_45166);
            Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
            ClientVersion.SetVersion(ClientVersionBuild.V1_15_0_52146);
            UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V3_4_0_45166);
            Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
        }
    }
}