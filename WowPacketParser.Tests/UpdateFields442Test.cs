using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using ActivePlayerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.ActivePlayerData;
using AreaTriggerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.AreaTriggerData;
using ContainerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.ContainerData;
using ConversationData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.ConversationData;
using CorpseData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.CorpseData;
using DynamicObjectData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.DynamicObjectData;
using GameObjectData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.GameObjectData;
using Handler = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.UpdateFieldHandler;
using ItemData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.ItemData;
using ObjectData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.ObjectData;
using PlayerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.PlayerData;
using SceneObjectData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.SceneObjectData;
using UnitData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.UnitData;
using VendorData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_2_59185.VendorData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields442Test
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
                    _bytes.Add(_current);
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
        private static byte[] I32(int value) => BitConverter.GetBytes(value);
        private static byte[] I64(long value) => BitConverter.GetBytes(value);
        private static byte[] F32(float value) => BitConverter.GetBytes(value);

        [Test]
        public void TestUnitUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 8); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 5) | (1u << 6) | (1u << 7), 32);

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(I64(0x1122334455667788L)); // Health
            bytes.AddRange(I64(0x0102030405060708L)); // MaxHealth
            bytes.AddRange(I32(42)); // DisplayID

            var packet = NewPacket(bytes.ToArray());
            var data = (UnitData)new Handler().ReadUpdateUnitData(packet);

            Assert.That(data.Health, Is.EqualTo(0x1122334455667788L));
            Assert.That(data.MaxHealth, Is.EqualTo(0x0102030405060708L));
            Assert.That(data.DisplayID, Is.EqualTo(42));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestPlayerUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 5); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 9), 32); // outer + PlayerFlags
            bits.WriteBits(0, 1); // noQuestLogChangesMask

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(U32(0x12345678u)); // PlayerFlags

            var packet = NewPacket(bytes.ToArray());
            var data = (PlayerData)new Handler().ReadUpdatePlayerData(packet);

            Assert.That(data.PlayerFlags, Is.EqualTo(0x12345678u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestItemUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 2); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 17) | (1u << 20), 32); // outer + ArtifactXP + ZoneFlags

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(U64(0x1122334455667788ul)); // ArtifactXP
            bytes.AddRange(U32(0x99AABBCCu)); // ZoneFlags

            var packet = NewPacket(bytes.ToArray());
            var data = (ItemData)new Handler().ReadUpdateItemData(packet);

            Assert.That(data.ArtifactXP, Is.EqualTo(0x1122334455667788ul));
            Assert.That(data.ZoneFlags, Is.EqualTo(0x99AABBCCu));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestContainerUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 2); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 1) | (1u << 2) | (1u << 3), 32); // outer + NumSlots + Slots outer[0]

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(U32(16)); // NumSlots
            bytes.AddRange(new byte[2]); // empty PackedGuid128 Slots[0]

            var packet = NewPacket(bytes.ToArray());
            var data = (ContainerData)new Handler().ReadUpdateContainerData(packet);

            Assert.That(data.NumSlots, Is.EqualTo(16u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestActivePlayerUpdate442MaskLayout()
        {
            // Word 12 bits 401..410: BankBagSlotFlags outer/7 entries,
            // QuestCompleted outer/item0.
            var word12 = (1u << 17); // bit 401 outer BankBagSlotFlags
            for (var bit = 18; bit <= 24; ++bit)
                word12 |= 1u << bit; // bits 402..408 BankBagSlotFlags[0..6]
            word12 |= 1u << 25; // bit 409 outer QuestCompleted
            word12 |= 1u << 26; // bit 410 QuestCompleted[0]

            // Word 44 bits 1410..1430: GlyphSlots/Glyphs outer and entries,
            // Field_4348 outer/item0.
            var word44 = 1u << 2; // bit 1410 outer GlyphSlots/Glyphs
            for (var bit = 3; bit <= 11; ++bit)
                word44 |= 1u << bit; // bits 1411..1419 GlyphSlots[0..8]
            for (var bit = 12; bit <= 20; ++bit)
                word44 |= 1u << bit; // bits 1420..1428 Glyphs[0..8]
            word44 |= 1u << 21; // bit 1429 outer Field_4348
            word44 |= 1u << 22; // bit 1430 Field_4348[0]

            var header = new List<byte>();
            header.AddRange(U32(1u << 12)); // maskMask word 12
            var bits = new BitWriter();
            bits.WriteBits(1u << 12, 14); // maskMask word 44
            bits.WriteBits(word12, 32);
            bits.WriteBits(word44, 32);
            header.AddRange(bits.ToArray());

            var fields = new List<byte>();
            for (var i = 0; i < 7; ++i)
                fields.AddRange(U32((uint)(0xA0 + i))); // BankBagSlotFlags
            fields.AddRange(U64(0x1122334455667788ul)); // QuestCompleted[0]
            for (var i = 0; i < 9; ++i)
            {
                fields.AddRange(U32((uint)(0xB0 + i))); // GlyphSlots
                fields.AddRange(U32((uint)(0xC0 + i))); // Glyphs
            }
            fields.AddRange(U64(0xD0D0D0D0D0D0D0D0ul)); // Field_4348[0]

            var bytes = new List<byte>(header);
            bytes.AddRange(fields);
            var packet = NewPacket(bytes.ToArray());
            var data = (ActivePlayerData)new Handler().ReadUpdateActivePlayerData(packet);

            for (var i = 0; i < 7; ++i)
                Assert.That(data.BankBagSlotFlags[i], Is.EqualTo((uint)(0xA0 + i)));
            Assert.That(data.QuestCompleted[0], Is.EqualTo(0x1122334455667788ul));
            for (var i = 0; i < 9; ++i)
            {
                Assert.That(data.GlyphSlots[i], Is.EqualTo((uint)(0xB0 + i)));
                Assert.That(data.Glyphs[i], Is.EqualTo((uint)(0xC0 + i)));
            }
            Assert.That(data.Field_4348[0], Is.EqualTo(0xD0D0D0D0D0D0D0D0ul));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestObjectUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(0xF, 4); // bit0 outer + EntryID/DynamicFlags/Scale

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(I32(123)); // EntryID
            bytes.AddRange(U32(0x12345678u)); // DynamicFlags
            bytes.AddRange(F32(1.5f)); // Scale

            var packet = NewPacket(bytes.ToArray());
            var data = (ObjectData)new Handler().ReadUpdateObjectData(packet);

            Assert.That(data.EntryID, Is.EqualTo(123));
            Assert.That(data.DynamicFlags, Is.EqualTo(0x12345678u));
            Assert.That(data.Scale, Is.EqualTo(1.5f));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestDynamicObjectUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(0x7F, 7); // bit0 outer + all six fields

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(new byte[2]); // empty PackedGuid128 Caster
            bytes.Add(3); // Type
            bytes.AddRange(I32(4)); // SpellXSpellVisualID
            bytes.AddRange(I32(5)); // SpellID
            bytes.AddRange(F32(1.5f)); // Radius
            bytes.AddRange(U32(6)); // CastTime

            var packet = NewPacket(bytes.ToArray());
            var data = (DynamicObjectData)new Handler().ReadUpdateDynamicObjectData(packet);

            Assert.That(data.Type, Is.EqualTo(3));
            Assert.That(data.SpellXSpellVisualID, Is.EqualTo(4));
            Assert.That(data.SpellID, Is.EqualTo(5));
            Assert.That(data.Radius, Is.EqualTo(1.5f));
            Assert.That(data.CastTime, Is.EqualTo(6u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestSceneObjectUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(0x1F, 5); // bit0 outer + four fields

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(I32(0x11223344)); // ScriptPackageID
            bytes.AddRange(U32(0x55667788u)); // RndSeedVal
            bytes.AddRange(new byte[2]); // empty PackedGuid128 CreatedBy
            bytes.AddRange(U32(9)); // SceneType

            var packet = NewPacket(bytes.ToArray());
            var data = (SceneObjectData)new Handler().ReadUpdateSceneObjectData(packet);

            Assert.That(data.ScriptPackageID, Is.EqualTo(0x11223344));
            Assert.That(data.RndSeedVal, Is.EqualTo(0x55667788u));
            Assert.That(data.SceneType, Is.EqualTo(9u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestConversationUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(0x9, 4); // bit0 outer + bit3 LastLineEndTime

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(I32(777)); // LastLineEndTime

            var packet = NewPacket(bytes.ToArray());
            var data = (ConversationData)new Handler().ReadUpdateConversationData(packet);

            Assert.That(data.LastLineEndTime, Is.EqualTo(777));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestVendorUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(0x3, 2); // bit0 outer + bit1 Flags

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(I32(0x12345678)); // Flags

            var packet = NewPacket(bytes.ToArray());
            var data = (VendorData)new Handler().ReadUpdateVendorData(packet);

            Assert.That(data.Flags, Is.EqualTo(0x12345678));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestCorpseUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 1); // maskMask[0]
            bits.WriteBits((1u << 0) | (1u << 2), 32); // outer + DynamicFlags

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(U32(0xCAFEBABEu)); // DynamicFlags

            var packet = NewPacket(bytes.ToArray());
            var data = (CorpseData)new Handler().ReadUpdateCorpseData(packet);

            Assert.That(data.DynamicFlags, Is.EqualTo(0xCAFEBABEu));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestGameObjectUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits((1u << 0) | (1u << 4), 20); // outer + DisplayID

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(I32(42)); // DisplayID

            var packet = NewPacket(bytes.ToArray());
            var data = (GameObjectData)new Handler().ReadUpdateGameObjectData(packet);

            Assert.That(data.DisplayID, Is.EqualTo(42));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [Test]
        public void TestAreaTriggerUpdate442MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits((1u << 0) | (1u << 12), 20); // outer + SpellID

            var bytes = new List<byte>(bits.ToArray());
            bytes.AddRange(I32(7)); // SpellID

            var packet = NewPacket(bytes.ToArray());
            var data = (AreaTriggerData)new Handler().ReadUpdateAreaTriggerData(packet);

            Assert.That(data.SpellID, Is.EqualTo(7));
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }
    }
}
