using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using ActivePlayerData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_15_1_53181.ActivePlayerData;
using Handler = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_15_1_53181.UpdateFieldHandler;
using UnitData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_15_1_53181.UnitData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields1151Test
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
        public void TestActivePlayerUpdate1151MaskLayout()
        {
            var word12 = (1u << 7);
            for (var bit = 8; bit <= 13; ++bit)
                word12 |= 1u << bit; // BankBagSlotFlags[0..5]
            word12 |= 1u << 14; // outer QuestCompleted
            word12 |= 1u << 15; // QuestCompleted[0]

            var word42 = 1u << 5; // outer GlyphSlots/Glyphs
            for (var bit = 6; bit <= 14; ++bit)
                word42 |= 1u << bit; // GlyphSlots
            for (var bit = 15; bit <= 23; ++bit)
                word42 |= 1u << bit; // Glyphs

            var header = new List<byte>();
            header.AddRange(U32(1u << 12)); // maskMask word 0: changesMask word 12
            var bits = new BitWriter();
            bits.WriteBits(1u << 10, 11); // maskMask word 1 bit 10: changesMask word 42
            bits.WriteBits(word12, 32);
            bits.WriteBits(word42, 32);
            bits.AlignByte();
            header.AddRange(bits.ToArray());

            var fields = new List<byte>();
            for (var i = 0; i < 6; ++i)
                fields.AddRange(U32((uint)(0xA0 + i)));
            fields.AddRange(U64(0x1122334455667788ul));
            for (var i = 0; i < 9; ++i)
            {
                fields.AddRange(U32((uint)(0xB0 + i)));
                fields.AddRange(U32((uint)(0xC0 + i)));
            }

            var bytes = Concat(header.ToArray(), fields.ToArray());
            var packet = NewPacket(bytes);
            var data = (ActivePlayerData)new Handler().ReadUpdateActivePlayerData(packet);

            Assert.That(data.BankBagSlotFlags.Length, Is.EqualTo(6));
            for (var i = 0; i < 6; ++i)
                Assert.That(data.BankBagSlotFlags[i], Is.EqualTo((uint)(0xA0 + i)));
            Assert.That(data.QuestCompleted[0], Is.EqualTo(0x1122334455667788ul));
            for (var i = 0; i < 9; ++i)
            {
                Assert.That(data.GlyphSlots[i], Is.EqualTo((uint)(0xB0 + i)));
                Assert.That(data.Glyphs[i], Is.EqualTo((uint)(0xC0 + i)));
            }
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestClassicEra1152Uses1151UpdateFieldHandler()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_15_2_54262);
            UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V3_4_0_45166);
            Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
        }

        [Test]
        public void TestUnitUpdate1151ScalingCurveMask()
        {
            var bits = new BitWriter();
            bits.WriteBits(1u << 1, 8); // maskMask word: changesMask word 1
            bits.WriteBits((1u << 0) | (1u << 6) | (1u << 7), 32); // bits 32, 38, 39
            bits.AlignByte();

            var bytes = Concat(bits.ToArray(), I32(0x11111111), I32(0x22222222));
            var packet = NewPacket(bytes);
            var data = (UnitData)new Handler().ReadUpdateUnitData(packet);

            Assert.That(data.ScalingHealthItemLevelCurveID, Is.EqualTo(0x11111111));
            Assert.That(data.ScalingDamageItemLevelCurveID, Is.EqualTo(0x22222222));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
