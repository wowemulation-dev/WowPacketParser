using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V440SpellHandler = WowPacketParserModule.V4_4_0_54481.Parsers.SpellHandler;
using V440CombatLogHandler = WowPacketParserModule.V4_4_0_54481.Parsers.CombatLogHandler;
using V440PetHandler = WowPacketParserModule.V4_4_0_54481.Parsers.PetHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V440442SpellExtraValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet NewPacket(byte[] bytes, int opcode)
        {
            return new Packet(bytes, opcode, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, int opcode, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = NewPacket(bytes, opcode);
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static int Opcode(ClientVersionBuild build, int oldOpcode, int newOpcode)
        {
            return build >= ClientVersionBuild.V4_4_2_59185 ? newOpcode : oldOpcode;
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_54481);
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_57244);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_57294);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_59069);
            yield return new TestCaseData(ClientVersionBuild.V4_4_2_59185);
            yield return new TestCaseData(ClientVersionBuild.V4_4_2_60895);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestActiveGlyphs(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // GlyphsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes((ushort)0)); // GlyphID
            bytes.Add(0); // IsFullUpdate bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C53, 0x510043), V440SpellHandler.HandleActiveGlyphs);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetFlatSpellModifier(ClientVersionBuild build)
        {
            var bytes = BuildSpellModifierPacket();
            AssertParsed(build, bytes, Opcode(build, 0x2C35, 0x510025), V440SpellHandler.HandleSetSpellModifierFlat);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetPctSpellModifier(ClientVersionBuild build)
        {
            var bytes = BuildSpellModifierPacket();
            AssertParsed(build, bytes, Opcode(build, 0x2C36, 0x510026), V440SpellHandler.HandleSetSpellModifierFlat);
        }

        private static byte[] BuildSpellModifierPacket()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellModifierCount
            bytes.Add(0); // SpellMod
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellModifierDataCount
            bytes.AddRange(BitConverter.GetBytes(0f)); // ModifierValue
            bytes.Add(0); // ClassIndex
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendKnownSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // InitialLogin bit
            bytes.AddRange(BitConverter.GetBytes(1)); // KnownSpellsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // FavoriteSpellsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // KnownSpellId
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C29, 0x510019), V440SpellHandler.HandleSendKnownSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendUnlearnSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // UnlearnSpellsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // KnownSpellId
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C2D, 0x51001D), V440SpellHandler.HandleSendUnlearnSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendSpellHistory(ClientVersionBuild build)
        {
            var bytes = BuildSpellHistoryPacket();
            AssertParsed(build, bytes, Opcode(build, 0x2C2A, 0x51001A), V440SpellHandler.HandleSendSpellHistory);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRefreshSpellHistory(ClientVersionBuild build)
        {
            var bytes = BuildSpellHistoryPacket();
            AssertParsed(build, bytes, Opcode(build, 0x2C2B, 0x51001B), V440SpellHandler.HandleSendSpellHistory);
        }

        private static byte[] BuildSpellHistoryPacket()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellHistoryEntryCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // ItemID
            bytes.AddRange(BitConverter.GetBytes(0)); // Category
            bytes.AddRange(BitConverter.GetBytes(0)); // RecoveryTime
            bytes.AddRange(BitConverter.GetBytes(0)); // CategoryRecoveryTime
            bytes.AddRange(BitConverter.GetBytes(0f)); // ModRate
            bytes.Add(0); // unused1/unused2/OnHold bits
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(Builds))]
        public void TestLearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpecializationID
            bytes.Add(0); // SuppressMessaging bit
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // LearnedSpellInfo bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C4C, 0x51003C), V440SpellHandler.HandleLearnedSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSupercededSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // LearnedSpellInfo bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C4B, 0x51003B), V440SpellHandler.HandleSupercededSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUnlearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // UnlearnedSpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // SuppressMessaging bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C4D, 0x51003D), V440SpellHandler.HandleUnlearnedSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetLearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(0)); // Spell ID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C4E, 0x51003E), V440PetHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetUnlearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(0)); // Spell ID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C4F, 0x51003F), V440PetHandler.HandlePetSpellsLearnedRemoved);
        }
    }
}
