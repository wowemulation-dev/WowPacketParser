using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using ActivePlayerData = WowPacketParserModule.V5_5_0_61735.UpdateFields.V1_15_8_63829.ActivePlayerData;
using AreaTriggerData = WowPacketParserModule.V5_5_0_61735.UpdateFields.V1_15_8_63829.AreaTriggerData;
using GameObjectData = WowPacketParserModule.V5_5_0_61735.UpdateFields.V1_15_8_63829.GameObjectData;
using Handler = WowPacketParserModule.V5_5_0_61735.UpdateFields.V1_15_8_63829.UpdateFieldHandler;
using PlayerData = WowPacketParserModule.V5_5_0_61735.UpdateFields.V1_15_8_63829.PlayerData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields1158Test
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
        public void TestClassicEra1158BoundsRouteTo1158Handler()
        {
            foreach (var build in new[] { ClientVersionBuild.V1_15_8_63829, ClientVersionBuild.V1_15_8_66564 })
            {
                ClientVersion.SetVersion(build);
                UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V5_5_0_61735);
                Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
            }
        }

        [Test]
        public void TestPlayerUpdate1158SubTreeMaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1u, 5); // mask word 0 present
            bits.WriteBits((1u << 0) | (1u << 29) | (1u << 30) | (1u << 31), 32);
            bits.WriteBits(0u, 1); // noQuestLogChangesMask

            var bytes = Concat(bits.ToArray(), I32(0x11223344), I32(0x55667788), new byte[] { 0x5A });
            var packet = NewPacket(bytes);
            var data = (PlayerData)new Handler().ReadUpdatePlayerData(packet);

            Assert.That(data.CurrentCombatTraitConfigSubTreeID, Is.EqualTo(0x11223344));
            Assert.That(data.TaxiMountAnimKitID, Is.EqualTo(0x55667788));
            Assert.That(data.CurrentBattlePetBreedQuality, Is.EqualTo((byte)0x5A));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestGameObjectUpdate1158AssistActionMask()
        {
            var bits = new BitWriter();
            bits.WriteBits((1u << 0) | (1u << 20), 21);

            var bytes = Concat(bits.ToArray(), new byte[] { 0x00 }); // HasAssistActionData = false
            var packet = NewPacket(bytes);
            var data = (GameObjectData)new Handler().ReadUpdateGameObjectData(packet);

            Assert.That(data.AssistActionData, Is.Null);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestAreaTriggerUpdate1158ThirtyFiveBitLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(3u, 3); // word1 bits 32 and 33
            var mask = Concat(U32((1u << 0) | (1u << 20)), bits.ToArray());

            var bytes = Concat(mask, U32(0x11223344), I32(2), new byte[] { 0x00 });
            var packet = NewPacket(bytes);
            var data = (AreaTriggerData)new Handler().ReadUpdateAreaTriggerData(packet);

            Assert.That(data.MovementStartTime, Is.EqualTo(0x11223344u));
            Assert.That(data.PathType, Is.EqualTo(2));
            Assert.That(data.Spline, Is.Null);
            Assert.That(data.Orbit, Is.Null);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestActivePlayerUpdate1158TailLayout()
        {
            var word12 = (1u << 22) // outer BankBagSlotFlags
                | (0x3Fu << 23) // BankBagSlotFlags[0..5] bits 407..412
                | (1u << 29) // outer GlyphSlots/Glyphs bit 413
                | (0x3u << 30); // GlyphSlots[0..1] bits 414..415
            var word13 = 0x7Fu // GlyphSlots[2..8] bits 416..422
                | (0x1FFu << 7) // Glyphs[0..8] bits 423..431
                | (1u << 16) // outer Field_4348 bit 432
                | (0x1FFFu << 17); // Field_4348[0..12] bits 433..445

            var bits = new BitWriter();
            bits.WriteBits((1u << 12) | (1u << 13), 14); // mask words 12 and 13
            bits.WriteBits(word12, 32);
            bits.WriteBits(word13, 32);

            var fields = new List<byte>();
            for (var i = 0; i < 6; ++i)
                fields.AddRange(U32((uint)(0xA0 + i))); // BankBagSlotFlags
            for (var i = 0; i < 9; ++i)
            {
                fields.AddRange(U32((uint)(0xB0 + i))); // GlyphSlots
                fields.AddRange(U32((uint)(0xC0 + i))); // Glyphs
            }
            for (var i = 0; i < 13; ++i)
                fields.AddRange(U64((ulong)(0xD000 + i))); // Field_4348

            var bytes = Concat(bits.ToArray(), fields.ToArray());
            var packet = NewPacket(bytes);
            var data = (ActivePlayerData)new Handler().ReadUpdateActivePlayerData(packet);

            Assert.That(data.BankBagSlotFlags.Length, Is.EqualTo(6));
            for (var i = 0; i < 6; ++i)
                Assert.That(data.BankBagSlotFlags[i], Is.EqualTo((uint)(0xA0 + i)));
            Assert.That(data.GlyphSlots.Length, Is.EqualTo(9));
            Assert.That(data.Glyphs.Length, Is.EqualTo(9));
            for (var i = 0; i < 9; ++i)
            {
                Assert.That(data.GlyphSlots[i], Is.EqualTo((uint)(0xB0 + i)));
                Assert.That(data.Glyphs[i], Is.EqualTo((uint)(0xC0 + i)));
            }
            for (var i = 0; i < 13; ++i)
                Assert.That(data.Field_4348[i], Is.EqualTo((ulong)(0xD000 + i)));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
