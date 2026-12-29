using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;
using ActivePlayerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_0_54481.ActivePlayerData;
using ContainerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_0_54481.ContainerData;
using Handler = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_0_54481.UpdateFieldHandler;
using ItemData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_0_54481.ItemData;
using ObjectData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_0_54481.ObjectData;
using PlayerData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_0_54481.PlayerData;
using UnitData = WowPacketParserModule.V4_4_0_54481.UpdateFields.V4_4_0_54481.UnitData;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class UpdateFields440Test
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

        [TestCase(ClientVersionBuild.V4_4_0_54481)]
        [TestCase(ClientVersionBuild.V4_4_0_54500)]
        [TestCase(ClientVersionBuild.V4_4_0_54501)]
        [TestCase(ClientVersionBuild.V4_4_0_54525)]
        [TestCase(ClientVersionBuild.V4_4_0_54558)]
        [TestCase(ClientVersionBuild.V4_4_0_54647)]
        [TestCase(ClientVersionBuild.V4_4_0_54670)]
        [TestCase(ClientVersionBuild.V4_4_0_54737)]
        [TestCase(ClientVersionBuild.V4_4_0_54851)]
        [TestCase(ClientVersionBuild.V4_4_0_55006)]
        [TestCase(ClientVersionBuild.V4_4_0_55460)]
        [TestCase(ClientVersionBuild.V4_4_0_55639)]
        [TestCase(ClientVersionBuild.V4_4_0_56014)]
        [TestCase(ClientVersionBuild.V4_4_0_56420)]
        [TestCase(ClientVersionBuild.V4_4_0_56489)]
        [TestCase(ClientVersionBuild.V4_4_0_56713)]
        [TestCase(ClientVersionBuild.V4_4_0_57244)]
        public void TestUpdateFieldHandlerSelection440(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            UpdateFields.LoadUFHandlers(typeof(Handler).Assembly, ClientVersionBuild.V4_4_0_54481);
            Assert.That(UpdateFields.GetHandler(), Is.TypeOf<Handler>());
        }

        [Test]
        public void TestActivePlayerUpdate440MaskLayout()
        {
            // changesMask word 12 (BankBagSlotFlags/QuestCompleted) and
            // word 42 (GlyphSlots/Glyphs).
            var word12 = 1u << 7; // BankBagSlotFlags outer
            for (var bit = 8; bit <= 14; ++bit)
                word12 |= 1u << bit; // BankBagSlotFlags[0..6]
            word12 |= 1u << 15; // QuestCompleted outer
            word12 |= 1u << 16; // QuestCompleted[0]

            var word42 = 1u << 6; // GlyphSlots/Glyphs outer
            for (var bit = 7; bit <= 15; ++bit)
                word42 |= 1u << bit; // GlyphSlots[0..8]
            for (var bit = 16; bit <= 24; ++bit)
                word42 |= 1u << bit; // Glyphs[0..8]

            var header = new List<byte>(U32(1u << 12));
            var bits = new BitWriter();
            bits.WriteBits(1u << 10, 11); // rawMaskMask word 42 (43 mask words -> 11 bits)
            bits.WriteBits(word12, 32);
            bits.WriteBits(word42, 32);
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

            var bytes = Concat(header.ToArray(), fields.ToArray());
            var packet = NewPacket(bytes);
            var data = (ActivePlayerData)new Handler().ReadUpdateActivePlayerData(packet);

            Assert.That(data.QuestCompleted.Length, Is.EqualTo(950));
            for (var i = 0; i < 7; ++i)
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
        public void TestUnitUpdate440MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 8); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 5) | (1u << 6) | (1u << 7), 32);

            var bytes = Concat(bits.ToArray(), I64(0x1122334455667788L), I64(0x0102030405060708L), I32(42));
            var packet = NewPacket(bytes);
            var data = (UnitData)new Handler().ReadUpdateUnitData(packet);

            Assert.That(data.Health, Is.EqualTo(0x1122334455667788L));
            Assert.That(data.MaxHealth, Is.EqualTo(0x0102030405060708L));
            Assert.That(data.DisplayID, Is.EqualTo(42));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestPlayerUpdate440MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 4); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 9), 32); // outer + PlayerFlags
            bits.WriteBits(0, 1); // noQuestLogChangesMask

            var bytes = Concat(bits.ToArray(), U32(0x12345678u));
            var packet = NewPacket(bytes);
            var data = (PlayerData)new Handler().ReadUpdatePlayerData(packet);

            Assert.That(data.PlayerFlags, Is.EqualTo(0x12345678u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestItemUpdate440MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 2); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 17), 32); // outer + ArtifactXP

            var bytes = Concat(bits.ToArray(), U64(0x1122334455667788ul));
            var packet = NewPacket(bytes);
            var data = (ItemData)new Handler().ReadUpdateItemData(packet);

            Assert.That(data.ArtifactXP, Is.EqualTo(0x1122334455667788ul));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestContainerUpdate440MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits(1, 2); // changesMask word 0
            bits.WriteBits((1u << 0) | (1u << 1), 32); // outer + NumSlots

            var bytes = Concat(bits.ToArray(), U32(0x87654321u));
            var packet = NewPacket(bytes);
            var data = (ContainerData)new Handler().ReadUpdateContainerData(packet);

            Assert.That(data.NumSlots, Is.EqualTo(0x87654321u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [Test]
        public void TestObjectUpdate440MaskLayout()
        {
            var bits = new BitWriter();
            bits.WriteBits((1u << 0) | (1u << 1) | (1u << 2), 4); // outer + EntryID + DynamicFlags

            var bytes = Concat(bits.ToArray(), I32(0x10203040), U32(0x50607080u));
            var packet = NewPacket(bytes);
            var data = (ObjectData)new Handler().ReadUpdateObjectData(packet);

            Assert.That(data.EntryID, Is.EqualTo(0x10203040));
            Assert.That(data.DynamicFlags, Is.EqualTo(0x50607080u));
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
