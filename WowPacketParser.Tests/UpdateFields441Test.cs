using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using ActivePlayerData57294 = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_1_57294.ActivePlayerData;
using ActivePlayerData57359 = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_1_57359.ActivePlayerData;
using ContainerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_1_57294.ContainerData;
using Handler57294 = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_1_57294.UpdateFieldHandler;
using Handler57359 = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_1_57359.UpdateFieldHandler;
using ItemData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_1_57294.ItemData;
using ObjectData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_1_57294.ObjectData;
using PlayerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_1_57294.PlayerData;
using UnitData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_1_57294.UnitData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields441Test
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
        private static byte[] I32(int value) => BitConverter.GetBytes(value);
        private static byte[] I64(long value) => BitConverter.GetBytes(value);

        [TestCase(ClientVersionBuild.V4_4_1_57294, typeof(Handler57294))]
        [TestCase(ClientVersionBuild.V4_4_1_57359, typeof(Handler57359))]
        [TestCase(ClientVersionBuild.V4_4_1_57564, typeof(Handler57359))]
        [TestCase(ClientVersionBuild.V4_4_1_57916, typeof(Handler57359))]
        [TestCase(ClientVersionBuild.V4_4_1_58158, typeof(Handler57359))]
        [TestCase(ClientVersionBuild.V4_4_1_58558, typeof(Handler57359))]
        [TestCase(ClientVersionBuild.V4_4_1_59069, typeof(Handler57359))]
        public void TestUpdateFieldHandlerSelection441(ClientVersionBuild build, Type expectedHandler)
        {
            ClientVersion.SetVersion(build);
            UpdateFields.LoadUFHandlers(typeof(Handler57294).Assembly, ClientVersionBuild.V4_4_0_54481);
            Assert.That(UpdateFields.GetHandler(), Is.TypeOf(expectedHandler));
        }

        [Test]
        public void TestActivePlayerUpdate44157294Split()
        {
            // changesMask word 0 (outer block), word 3 (bits 124/125),
            // and word 12 (bits 401..410 BankBagSlotFlags/QuestCompleted).
            var word3 = (1u << 6) | (1u << 28) | (1u << 29); // changesMask[102] + TransportServerTime + Field_15BC
            var word12 = 1u << 17; // BankBagSlotFlags outer
            for (var bit = 18; bit <= 24; ++bit)
                word12 |= 1u << bit; // BankBagSlotFlags[0..6]
            word12 |= 1u << 25; // QuestCompleted outer
            word12 |= 1u << 26; // QuestCompleted[0]

            var header = new List<byte>(U32((1u << 3) | (1u << 12))); // rawMaskMask word 0
            var bits = new BitWriter();
            bits.WriteBits(0, 12); // rawMaskMask word 1 (44 mask words -> 12 bits)
            bits.WriteBits(word3, 32);
            bits.WriteBits(word12, 32);
            header.AddRange(bits.ToArray());

            var fields = new List<byte>();
            fields.AddRange(I32(0x11112222)); // TransportServerTime
            fields.AddRange(I32(0x33334444)); // Field_15BC
            fields.Add(0x00); // ResetBitReader + HasPetStable = 0
            for (var i = 0; i < 7; ++i)
                fields.AddRange(U32((uint)(0xA0 + i))); // BankBagSlotFlags
            fields.AddRange(U64(0x1122334455667788ul)); // QuestCompleted[0]

            var bytes = Concat(header.ToArray(), fields.ToArray());
            var packet = NewPacket(bytes);
            var data = (ActivePlayerData57294)new Handler57294().ReadUpdateActivePlayerData(packet);

            Assert.That(data.TransportServerTime, Is.EqualTo(0x11112222));
            Assert.That(data.Field_15BC, Is.EqualTo(0x33334444));
            Assert.That(data.QuestCompleted.Length, Is.EqualTo(960));
            for (var i = 0; i < 7; ++i)
                Assert.That(data.BankBagSlotFlags[i], Is.EqualTo((uint)(0xA0 + i)));
            Assert.That(data.QuestCompleted[0], Is.EqualTo(0x1122334455667788ul));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestActivePlayerUpdate44157359Split()
        {
            // changesMask word 12 (BankBagSlotFlags/QuestCompleted) and
            // word 44 (GlyphSlots/Glyphs/Field_4348).
            var word12 = 1u << 17; // BankBagSlotFlags outer
            for (var bit = 18; bit <= 24; ++bit)
                word12 |= 1u << bit; // BankBagSlotFlags[0..6]
            word12 |= 1u << 25; // QuestCompleted outer
            word12 |= 1u << 26; // QuestCompleted[0]

            var word44 = 1u << 2; // GlyphSlots/Glyphs outer
            for (var bit = 3; bit <= 11; ++bit)
                word44 |= 1u << bit; // GlyphSlots[0..8]
            for (var bit = 12; bit <= 20; ++bit)
                word44 |= 1u << bit; // Glyphs[0..8]
            word44 |= 1u << 21; // Field_4348 outer
            word44 |= 1u << 22; // Field_4348[0]

            var header = new List<byte>(U32(1u << 12));
            var bits = new BitWriter();
            bits.WriteBits(1u << 12, 14); // rawMaskMask word 44 (46 mask words -> 14 bits)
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

            var bytes = Concat(header.ToArray(), fields.ToArray());
            var packet = NewPacket(bytes);
            var data = (ActivePlayerData57359)new Handler57359().ReadUpdateActivePlayerData(packet);

            Assert.That(data.QuestCompleted.Length, Is.EqualTo(1000));
            for (var i = 0; i < 7; ++i)
                Assert.That(data.BankBagSlotFlags[i], Is.EqualTo((uint)(0xA0 + i)));
            Assert.That(data.QuestCompleted[0], Is.EqualTo(0x1122334455667788ul));
            for (var i = 0; i < 9; ++i)
            {
                Assert.That(data.GlyphSlots[i], Is.EqualTo((uint)(0xB0 + i)));
                Assert.That(data.Glyphs[i], Is.EqualTo((uint)(0xC0 + i)));
            }
            Assert.That(data.Field_4348[0], Is.EqualTo(0xD0D0D0D0D0D0D0D0ul));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestActivePlayerTimerunningUpdate44157359()
        {
            var word3 = (1u << 6) | (1u << 28) | (1u << 29); // changesMask[102] + TransportServerTime + TimerunningSeasonID

            var header = new List<byte>(U32(1u << 3));
            var bits = new BitWriter();
            bits.WriteBits(0, 14);
            bits.WriteBits(word3, 32);
            header.AddRange(bits.ToArray());

            var fields = new List<byte>();
            fields.AddRange(I32(0x11112222)); // TransportServerTime
            fields.AddRange(I32(0x55667788)); // TimerunningSeasonID
            fields.Add(0x00); // ResetBitReader + HasPetStable = 0

            var bytes = Concat(header.ToArray(), fields.ToArray());
            var packet = NewPacket(bytes);
            var data = (ActivePlayerData57359)new Handler57359().ReadUpdateActivePlayerData(packet);

            Assert.That(data.TransportServerTime, Is.EqualTo(0x11112222));
            Assert.That(data.TimerunningSeasonID, Is.EqualTo(0x55667788));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestUnitUpdate441MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 8); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 5) | (1u << 6) | (1u << 7), 32);

            var bytes = Concat(bits.ToArray(), I64(0x1122334455667788L), I64(0x0102030405060708L), I32(42));
            var packet = NewPacket(bytes);
            var data = (UnitData)new Handler57294().ReadUpdateUnitData(packet);

            Assert.That(data.Health, Is.EqualTo(0x1122334455667788L));
            Assert.That(data.MaxHealth, Is.EqualTo(0x0102030405060708L));
            Assert.That(data.DisplayID, Is.EqualTo(42));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestPlayerUpdate441MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 5); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 9), 32); // outer + PlayerFlags
            bits.WriteBits(0, 1); // noQuestLogChangesMask

            var bytes = Concat(bits.ToArray(), U32(0x12345678u));
            var packet = NewPacket(bytes);
            var data = (PlayerData)new Handler57294().ReadUpdatePlayerData(packet);

            Assert.That(data.PlayerFlags, Is.EqualTo(0x12345678u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestItemUpdate441MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 2); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 17), 32); // outer + ArtifactXP

            var bytes = Concat(bits.ToArray(), U64(0x1122334455667788ul));
            var packet = NewPacket(bytes);
            var data = (ItemData)new Handler57294().ReadUpdateItemData(packet);

            Assert.That(data.ArtifactXP, Is.EqualTo(0x1122334455667788ul));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestContainerUpdate441MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 2); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 1), 32); // outer + NumSlots

            var bytes = Concat(bits.ToArray(), U32(0x87654321u));
            var packet = NewPacket(bytes);
            var data = (ContainerData)new Handler57294().ReadUpdateContainerData(packet);

            Assert.That(data.NumSlots, Is.EqualTo(0x87654321u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestObjectUpdate441MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits((1u << 0) | (1u << 1) | (1u << 2), 4); // outer + EntryID + DynamicFlags

            var bytes = Concat(bits.ToArray(), I32(0x10203040), U32(0x50607080u));
            var packet = NewPacket(bytes);
            var data = (ObjectData)new Handler57294().ReadUpdateObjectData(packet);

            Assert.That(data.EntryID, Is.EqualTo(0x10203040));
            Assert.That(data.DynamicFlags, Is.EqualTo(0x50607080u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
