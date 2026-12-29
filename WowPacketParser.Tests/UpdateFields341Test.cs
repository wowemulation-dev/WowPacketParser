using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using ActivePlayerData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_1_47014.ActivePlayerData;
using AreaTriggerData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_1_47014.AreaTriggerData;
using Handler = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_1_47014.UpdateFieldHandler;
using PVPInfo = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_1_47014.PVPInfo;
using TraitConfig = WowPacketParserModule.V3_4_0_45166.UpdateFields.V3_4_1_47014.TraitConfig;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields341Test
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
        public void TestClassicEra341BoundsRouteTo341Handler()
        {
            foreach (var build in new[] { ClientVersionBuild.V3_4_1_47612, ClientVersionBuild.V3_4_1_49936 })
            {
                ClientVersion.SetVersion(build);
                UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V3_4_0_45166);
                Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
            }
        }

        [Test]
        public void TestActivePlayerUpdate341CorrectionFields()
        {
            var rawWord0 = (1u << 0) | (1u << 22) | (1u << 23); // master bit, Coinage, XP
            var rawWord3 = (1u << 2) | (1u << 12); // bit 98 gate, ActiveCombatTraitConfigID bit 108
            var bits = new BitWriter();
            bits.WriteBits(0u, 16); // high 16 bits of the 48-bit mask-word mask
            bits.WriteBits(rawWord0, 32);
            bits.WriteBits(rawWord3, 32);

            var bytes = Concat(U32((1u << 0) | (1u << 3)), bits.ToArray(),
                U64(0x1122334455667788ul), I32(0x12345678), U32(0xAABBCCDD));
            var packet = NewPacket(bytes);
            var data = (ActivePlayerData)new Handler().ReadUpdateActivePlayerData(packet);

            Assert.That(data.Coinage, Is.EqualTo(0x1122334455667788ul));
            Assert.That(data.XP, Is.EqualTo(0x12345678));
            Assert.That(data.ActiveCombatTraitConfigID, Is.EqualTo(0xAABBCCDDu));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestActivePlayerUpdate341GlyphAndPvpInfoTail()
        {
            var rawWord18 = (1u << 18) | (1u << 19); // PvpInfo outer bit 594, inner bit 595
            var rawWord46 = (1u << 27) | (1u << 28); // glyph outer bit 1499, GlyphSlots[0] bit 1500
            var rawWord47 = 1u << 2; // Glyphs[0] bit 1506
            var bits = new BitWriter();
            bits.WriteBits(0xC000u, 16); // mask words 46 and 47 present
            bits.WriteBits(rawWord18, 32);
            bits.WriteBits(rawWord46, 32);
            bits.WriteBits(rawWord47, 32);

            var pvpMask = new BitWriter();
            pvpMask.WriteBits((1u << 0) | (1u << 2) | (1u << 18), 19); // gate, Bracket, SeasonRoundsWon

            var bytes = Concat(U32(1u << 18), bits.ToArray(),
                U32(0xAABBCCDD), U32(0x11223344),
                pvpMask.ToArray(), new byte[] { 0xFE }, U32(0x01020304));
            var packet = NewPacket(bytes);
            var data = (ActivePlayerData)new Handler().ReadUpdateActivePlayerData(packet);

            Assert.That(data.GlyphSlots[0], Is.EqualTo(0xAABBCCDDu));
            Assert.That(data.Glyphs[0], Is.EqualTo(0x11223344u));
            Assert.That(data.PvpInfo.Length, Is.EqualTo(7));
            Assert.That(((PVPInfo)data.PvpInfo[0]).Bracket, Is.EqualTo((sbyte)-2));
            Assert.That(((PVPInfo)data.PvpInfo[0]).SeasonRoundsWon, Is.EqualTo(0x01020304u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestAreaTriggerUpdate341TwentyBitLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits((1u << 0) | (1u << 7) | (1u << 11), 20);

            var bytes = Concat(bits.ToArray(), U32(0x11223344), U32(0x55667788));
            var packet = NewPacket(bytes);
            var data = (AreaTriggerData)new Handler().ReadUpdateAreaTriggerData(packet);

            Assert.That(data.Duration, Is.EqualTo(0x11223344u));
            Assert.That(data.TimeToTargetPos, Is.EqualTo(0x55667788u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestTraitConfigUpdate341ConditionalTypeFields()
        {
            var bits = new BitWriter();
            bits.WriteBits((1u << 4) | (1u << 5) | (1u << 6), 12); // Type and SkillLineID bits

            var bytes = Concat(bits.ToArray(), I32(2), I32(0x1234));
            var packet = NewPacket(bytes);
            var data = (TraitConfig)Handler.ReadUpdateTraitConfig(packet);

            Assert.That(data.Type, Is.EqualTo(2));
            Assert.That(data.SkillLineID, Is.EqualTo(0x1234));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
