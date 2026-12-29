using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using Handler = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_14_4_51146.UpdateFieldHandler;
using ActivePlayerData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_14_4_51146.ActivePlayerData;
using ConversationActor = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_14_4_51146.ConversationActor;
using CorpseData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_14_4_51146.CorpseData;
using ItemData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_14_4_51146.ItemData;
using PlayerData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_14_4_51146.PlayerData;
using PVPInfo = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_14_4_51146.PVPInfo;
using UnitData = WowPacketParserModule.V3_4_0_45166.UpdateFields.V1_14_4_51146.UnitData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields1144Test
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
        private static byte[] I32(int value) => BitConverter.GetBytes(value);
        private static byte[] U32(uint value) => BitConverter.GetBytes(value);
        private static byte[] I64(long value) => BitConverter.GetBytes(value);
        private static byte[] U64(ulong value) => BitConverter.GetBytes(value);
        private static byte[] F32(float value) => BitConverter.GetBytes(value);

        [Test]
        public void TestPlayerUpdate1144MaskLayout()
        {
            var mask0 = (1u << 0) | (1u << 12) | (1u << 19) | (1u << 30);
            var mask2 = (1u << 13) | (1u << 14) | (1u << 20) | (1u << 21);
            var bits = new BitWriter();
            bits.WriteBits(5, 4); // rawChangesMask words 0 and 2
            bits.WriteBits(mask0, 32);
            bits.WriteBits(mask2, 32);
            bits.WriteBits(0, 1); // noQuestLogChangesMask
            bits.AlignByte();

            var bytes = Concat(bits.ToArray(),
                new[] { (byte)0x7B },
                I32(0x11223344),
                I32(0x55667788),
                F32(1.5f),
                U32(0x99AABBCC));

            var packet = NewPacket(bytes);
            var data = (PlayerData)new Handler().ReadUpdatePlayerData(packet);

            Assert.That(data.PartyType[0], Is.EqualTo((byte)0x7B));
            Assert.That(data.NumBankSlots, Is.Null);
            Assert.That(data.Field_88, Is.EqualTo(0x11223344));
            Assert.That(data.CurrentBattlePetSpeciesID, Is.EqualTo(0x55667788));
            Assert.That(data.AvgItemLevel[0], Is.EqualTo(1.5f));
            Assert.That(data.Field_3120[0], Is.EqualTo(0x99AABBCCu));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestPlayerCreate1144Layout()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_4_51829);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[6]); // three empty packed GUIDs
            bytes.AddRange(U32(0x11111111)); // PlayerFlags
            bytes.AddRange(U32(0x22222222)); // PlayerFlagsEx
            bytes.AddRange(U32(0x33333333)); // GuildRankID
            bytes.AddRange(U32(0x44444444)); // GuildDeleteDate
            bytes.AddRange(I32(0x55)); // GuildLevel
            bytes.AddRange(U32(0)); // Customizations size
            bytes.Add((byte)0x66); // PartyType[0]
            bytes.Add((byte)0x77); // NumBankSlots
            bytes.Add((byte)0x88); // NativeSex
            bytes.Add((byte)0x99); // Inebriation
            bytes.Add((byte)0xAA); // PvpTitle
            bytes.Add((byte)0xBB); // ArenaFaction
            bytes.Add((byte)0xCC); // PvpRank
            bytes.AddRange(I32(0x12345678)); // Field_88
            bytes.AddRange(U32(0x01020304)); // DuelTeam
            bytes.AddRange(I32(0x05060708)); // GuildTimeStamp
            for (var i = 0; i < 19; ++i)
            {
                bytes.AddRange(I32(0));
                bytes.AddRange(U16(0));
                bytes.AddRange(U16(0));
            }
            bytes.AddRange(I32(0x0A0B0C0D)); // PlayerTitle
            bytes.AddRange(I32(0x0E0F1011)); // FakeInebriation
            bytes.AddRange(U32(0x12131415)); // VirtualPlayerRealm
            bytes.AddRange(U32(0x16171819)); // CurrentSpecID
            bytes.AddRange(I32(0x1A1B1C1D)); // TaxiMountAnimKitID
            for (var i = 0; i < 6; ++i)
                bytes.AddRange(F32(0.5f + i * 0.5f));
            bytes.Add((byte)0xAB); // CurrentBattlePetBreedQuality
            bytes.AddRange(I32(0x11223344)); // HonorLevel
            bytes.AddRange(I64(0x0102030405060708)); // LogoutTime
            bytes.AddRange(U32(0)); // ArenaCooldowns size
            bytes.AddRange(I32(0x55667788)); // CurrentBattlePetSpeciesID
            bytes.AddRange(U32(2)); // VisualItemReplacements size
            for (var i = 0; i < 19; ++i)
                bytes.AddRange(U32((uint)(i + 1)));
            bytes.AddRange(I32(0x01010101));
            bytes.AddRange(I32(0x02020202));

            var packet = NewPacket(bytes.ToArray());
            var data = (PlayerData)new Handler().ReadCreatePlayerData(packet, UpdateFieldFlag.None);

            Assert.That(data.PartyType[0], Is.EqualTo((byte)0x66));
            Assert.That(data.PartyType[1], Is.Null);
            Assert.That(data.NumBankSlots, Is.EqualTo((byte)0x77));
            Assert.That(data.Field_88, Is.EqualTo(0x12345678));
            Assert.That(data.CurrentBattlePetSpeciesID, Is.EqualTo(0x55667788));
            Assert.That(data.VisualItemReplacements.Count, Is.EqualTo(2));
            Assert.That(data.VisualItemReplacements[0], Is.EqualTo(0x01010101));
            Assert.That(data.VisualItemReplacements[1], Is.EqualTo(0x02020202));
            Assert.That(data.Field_3120[18], Is.EqualTo(19u));
            Assert.That(data.AvgItemLevel[5], Is.EqualTo(3.0f));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestActivePlayerUpdate1144BankBagShift()
        {
            var word19 = 0u;
            for (var bit = 20; bit <= 28; ++bit)
                word19 |= 1u << bit;
            var word47 = 0u;
            for (var bit = 7; bit <= 19; ++bit)
                word47 |= 1u << bit;

            var header = new List<byte>();
            header.AddRange(U32(1u << 19)); // mask mask word 0: changes mask word 19
            var bits = new BitWriter();
            bits.WriteBits(1u << 15, 16); // mask mask word 1: changes mask word 47
            bits.WriteBits(word19, 32);
            bits.WriteBits(word47, 32);
            bits.AlignByte();
            header.AddRange(bits.ToArray());

            var fields = new List<byte>();
            for (var i = 0; i < 6; ++i)
                fields.AddRange(U32((uint)(0xA0 + i)));
            fields.AddRange(U64(0x1122334455667788ul));
            for (var i = 0; i < 6; ++i)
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
            for (var i = 0; i < 6; ++i)
            {
                Assert.That(data.GlyphSlots[i], Is.EqualTo((uint)(0xB0 + i)));
                Assert.That(data.Glyphs[i], Is.EqualTo((uint)(0xC0 + i)));
            }
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestCorpseUpdate1144ConditionalMask()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 1); // conditional mask wrapper is present
            bits.WriteBits((1u << 0) | (1u << 2), 32); // outer + DynamicFlags
            bits.AlignByte();

            var bytes = Concat(bits.ToArray(), U32(0xDEADBEEF));
            var packet = NewPacket(bytes);
            var data = (CorpseData)new Handler().ReadUpdateCorpseData(packet);

            Assert.That(data.DynamicFlags, Is.EqualTo(0xDEADBEEFu));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));

            var emptyPacket = NewPacket(new byte[] { 0x00 });
            var emptyData = (CorpseData)new Handler().ReadUpdateCorpseData(emptyPacket);
            Assert.That(emptyData.DynamicFlags, Is.Null);
            Assert.That(emptyPacket.Position, Is.EqualTo(1));
        }

        [Test]
        public void TestPVPInfoUpdate1144Mask19()
        {
            var mask = (1u << 0) | (1u << 2) | (1u << 3) | (1u << 15) | (1u << 18);
            var bits = new BitWriter();
            bits.WriteBits(mask, 19);
            bits.AlignByte();

            var bytes = Concat(bits.ToArray(),
                new[] { unchecked((byte)-5) },
                I32(0x11223344),
                U32(0x55667788),
                U32(0x99AABBCC));

            var packet = NewPacket(bytes);
            var data = (PVPInfo)Handler.ReadUpdatePVPInfo(packet);

            Assert.That(data.Bracket, Is.EqualTo((sbyte)-5));
            Assert.That(data.PvpRatingID, Is.EqualTo(0x11223344));
            Assert.That(data.WeeklyRoundsPlayed, Is.EqualTo(0x55667788u));
            Assert.That(data.SeasonRoundsWon, Is.EqualTo(0x99AABBCCu));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestConversationActor1144Layout()
        {
            var creatureBytes = Concat(new[] { (byte)0x80 },
                I32(42),
                U32(1001),
                U32(2002));
            var creaturePacket = NewPacket(creatureBytes);
            var creatureActor = (ConversationActor)Handler.ReadCreateConversationActor(creaturePacket);
            Assert.That(creatureActor.Type, Is.EqualTo(1u));
            Assert.That(creatureActor.Id, Is.EqualTo(42));
            Assert.That(creatureActor.CreatureID, Is.EqualTo(1001u));
            Assert.That(creatureActor.CreatureDisplayInfoID, Is.EqualTo(2002u));
            Assert.That(creaturePacket.Position, Is.EqualTo(creatureBytes.Length));

            var guidBytes = Concat(new[] { (byte)0x00 }, I32(43), new byte[2]);
            var guidPacket = NewPacket(guidBytes);
            var guidActor = (ConversationActor)Handler.ReadUpdateConversationActor(guidPacket);
            Assert.That(guidActor.Type, Is.EqualTo(0u));
            Assert.That(guidActor.Id, Is.EqualTo(43));
            Assert.That(guidPacket.Position, Is.EqualTo(guidBytes.Length));
        }

        [Test]
        public void TestUnitUpdate1144EightMaskWords()
        {
            var bits = new BitWriter();
            bits.WriteBits(9, 8); // maskMask bits 0 and 3
            bits.WriteBits(1u << 0, 32);
            bits.WriteBits((1u << 0) | (1u << 13), 32); // changesMask[96] outer and changesMask[109] FlightCapabilityID
            bits.AlignByte();

            var bytes = Concat(bits.ToArray(), I32(0x12345678));
            var packet = NewPacket(bytes);
            var data = (UnitData)new Handler().ReadUpdateUnitData(packet);

            Assert.That(data.FlightCapabilityID, Is.EqualTo(0x12345678));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestItemUpdate1144BonusKeyMask()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V1_14_4_51829);
            var bits = new BitWriter();
            bits.WriteBits(1, 2); // rawChangesMask word 0
            bits.WriteBits((1u << 0) | (1u << 21) | (1u << 22), 32);
            bits.AlignByte();

            var bytes = Concat(bits.ToArray(),
                I32(0x11111111), // ItemBonusKey ItemID
                U32(0), // bonus list count
                U16(0x1234)); // DEBUGItemLevel

            var packet = NewPacket(bytes);
            var data = (ItemData)new Handler().ReadUpdateItemData(packet);

            Assert.That(data.DEBUGItemLevel, Is.EqualTo((ushort)0x1234));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
