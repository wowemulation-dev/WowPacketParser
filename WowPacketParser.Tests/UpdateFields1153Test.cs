using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using ActivePlayerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V1_15_3_55515.ActivePlayerData;
using Handler = WowPacketParserModule.V4_4_0_54481.UpdateFields.V1_15_3_55515.UpdateFieldHandler;
using UnitData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V1_15_3_55515.UnitData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields1153Test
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

        private static byte[] U16(ushort value) => BitConverter.GetBytes(value);
        private static byte[] U32(uint value) => BitConverter.GetBytes(value);
        private static byte[] I32(int value) => BitConverter.GetBytes(value);
        private static byte[] U64(ulong value) => BitConverter.GetBytes(value);
        private static byte[] F32(float value) => BitConverter.GetBytes(value);

        [Test]
        public void TestClassicEra1153BoundsRouteTo1153Handler()
        {
            foreach (var build in new[] { ClientVersionBuild.V1_15_3_55515, ClientVersionBuild.V1_15_3_56626 })
            {
                ClientVersion.SetVersion(build);
                UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V4_4_0_54481);
                Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
            }
        }

        [Test]
        public void TestUnitUpdate1153ScalingCurveMask()
        {
            var bits = new BitWriter();
            bits.WriteBits(1u << 1, 8); // maskMask word 1 (bits 32..63)
            bits.WriteBits((1u << 0) | (1u << 6) | (1u << 7), 32); // bits 32, 38, 39

            var bytes = Concat(bits.ToArray(), I32(0x11111111), I32(0x22222222));
            var packet = NewPacket(bytes);
            var data = (UnitData)new Handler().ReadUpdateUnitData(packet);

            Assert.That(data.ScalingHealthItemLevelCurveID, Is.EqualTo(0x11111111));
            Assert.That(data.ScalingDamageItemLevelCurveID, Is.EqualTo(0x22222222));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestUnitUpdate1153ShiftedGuardsAfterBit104()
        {
            var bits = new BitWriter();
            bits.WriteBits(1u << 3, 8); // maskMask word 3 (bits 96..127)
            var word = (1u << 0) // changesMask[96] outer
                | (1u << 13) // changesMask[109] SilencedSchoolMask
                | (1u << 16) // changesMask[112] outer NpcFlags
                | (1u << 17) // changesMask[113] NpcFlags[0]
                | (1u << 18) // changesMask[114] NpcFlags[1]
                | (1u << 19) // changesMask[115] outer PowerRegen
                | (1u << 20); // changesMask[116] PowerRegenFlatModifier[0]
            bits.WriteBits(word, 32);

            var bytes = Concat(bits.ToArray(),
                U32(0x11223344),
                U32(0x1111),
                U32(0x2222),
                F32(1.0f));
            var packet = NewPacket(bytes);
            var data = (UnitData)new Handler().ReadUpdateUnitData(packet);

            Assert.That(data.SilencedSchoolMask, Is.EqualTo(0x11223344u));
            Assert.That(data.NpcFlags[0], Is.EqualTo(0x1111u));
            Assert.That(data.NpcFlags[1], Is.EqualTo(0x2222u));
            Assert.That(data.PowerRegenFlatModifier[0], Is.EqualTo(1.0f));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestActivePlayerUpdate1153Layout()
        {
            var word3 = (1u << 8) // changesMask[104] scalar block
                | (1u << 24) // TransportServerTime
                | (1u << 25) // Field_15BC
                | (1u << 26) // ActiveCombatTraitConfigID
                | (1u << 27) // GlyphsEnabled
                | (1u << 28) // LfgRoles
                | (1u << 30) // NumStableSlots
                | (1u << 31); // InvSlots outer
            var word4 = 1u << 0; // InvSlots[0]
            var word12 = (1u << 8) // BankBagSlotFlags outer
                | unchecked((uint)(0x3F << 9)) // BankBagSlotFlags[0..5]
                | (1u << 15) // QuestCompleted outer
                | (1u << 16); // QuestCompleted[0]
            var word42 = (1u << 16) // GlyphSlots/Glyphs outer
                | unchecked((uint)(0x3F << 17)) // GlyphSlots[0..5]
                | unchecked((uint)(0x3F << 23)); // Glyphs[0..5]

            var header = new List<byte>();
            header.AddRange(U32((1u << 3) | (1u << 4) | (1u << 12))); // maskMask words 3, 4 and 12
            var bits = new BitWriter();
            bits.WriteBits(1u << 10, 11); // maskMask word 42
            bits.WriteBits(word3, 32);
            bits.WriteBits(word4, 32);
            bits.WriteBits(word12, 32);
            bits.WriteBits(word42, 32);
            header.AddRange(bits.ToArray());

            var fields = new List<byte>();
            fields.AddRange(I32(0x11)); // TransportServerTime
            fields.AddRange(I32(0x22)); // Field_15BC
            fields.AddRange(U32(0x33)); // ActiveCombatTraitConfigID
            fields.AddRange(U16(0x44)); // GlyphsEnabled
            fields.Add(0x05); // LfgRoles
            fields.Add(0x06); // NumStableSlots
            fields.Add(0x00); // HasPetStable bit
            fields.AddRange(new byte[2]); // InvSlots[0] empty packed GUID
            for (var i = 0; i < 6; ++i)
                fields.AddRange(U32((uint)(0xA0 + i))); // BankBagSlotFlags
            fields.AddRange(U64(0x1122334455667788ul)); // QuestCompleted[0]
            for (var i = 0; i < 6; ++i)
            {
                fields.AddRange(U32((uint)(0xB0 + i))); // GlyphSlots
                fields.AddRange(U32((uint)(0xC0 + i))); // Glyphs
            }

            var bytes = Concat(header.ToArray(), fields.ToArray());
            var packet = NewPacket(bytes);
            var data = (ActivePlayerData)new Handler().ReadUpdateActivePlayerData(packet);

            Assert.That(data.TransportServerTime, Is.EqualTo(0x11));
            Assert.That(data.Field_15BC, Is.EqualTo(0x22));
            Assert.That(data.ActiveCombatTraitConfigID, Is.EqualTo(0x33u));
            Assert.That(data.GlyphsEnabled, Is.EqualTo(0x44));
            Assert.That(data.LfgRoles, Is.EqualTo(0x05));
            Assert.That(data.NumStableSlots, Is.EqualTo(0x06));
            Assert.That(data.BankBagSlotFlags.Length, Is.EqualTo(6));
            for (var i = 0; i < 6; ++i)
                Assert.That(data.BankBagSlotFlags[i], Is.EqualTo((uint)(0xA0 + i)));
            Assert.That(data.QuestCompleted.Length, Is.EqualTo(960));
            Assert.That(data.QuestCompleted[0], Is.EqualTo(0x1122334455667788ul));
            Assert.That(data.GlyphSlots.Length, Is.EqualTo(6));
            Assert.That(data.Glyphs.Length, Is.EqualTo(6));
            for (var i = 0; i < 6; ++i)
            {
                Assert.That(data.GlyphSlots[i], Is.EqualTo((uint)(0xB0 + i)));
                Assert.That(data.Glyphs[i], Is.EqualTo((uint)(0xC0 + i)));
            }
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
