using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;
using V550CombatLogHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CombatLogHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1159255256554SpellExtraValidationTest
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

        private static bool Is255(ClientVersionBuild build)
        {
            return build == ClientVersionBuild.V2_5_5_65417 || build == ClientVersionBuild.V2_5_5_68101;
        }

        private static int Opcode(ClientVersionBuild build, int commonOffset, int offset255)
        {
            return (Is255(build) ? 0x630000 : 0x660000) + (Is255(build) ? offset255 : commonOffset);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_65417);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_68101);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestActiveGlyphs(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // GlyphsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes((ushort)0)); // GlyphID
            bytes.Add(0); // IsFullUpdate bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x45, 0x43), V550SpellHandler.HandleActiveGlyphs);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetFlatSpellModifier(ClientVersionBuild build)
        {
            var bytes = BuildSpellModifierPacket();
            AssertParsed(build, bytes, Opcode(build, 0x25, 0x25), V550CombatLogHandler.HandleSetSpellModifierFlat);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetPctSpellModifier(ClientVersionBuild build)
        {
            var bytes = BuildSpellModifierPacket();
            AssertParsed(build, bytes, Opcode(build, 0x26, 0x26), V550CombatLogHandler.HandleSetSpellModifierFlat);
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
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x19, 0x19), V550SpellHandler.HandleSendKnownSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendUnlearnSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // UnlearnSpellsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // KnownSpellId
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x1D, 0x1D), V550SpellHandler.HandleSendUnlearnSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendSpellHistory(ClientVersionBuild build)
        {
            var bytes = BuildSpellHistoryPacket();
            AssertParsed(build, bytes, Opcode(build, 0x1A, 0x1A), V550SpellHandler.HandleSendSpellHistory);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRefreshSpellHistory(ClientVersionBuild build)
        {
            var bytes = BuildSpellHistoryPacket();
            AssertParsed(build, bytes, Opcode(build, 0x1B, 0x1B), V550SpellHandler.HandleSendSpellHistory);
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
            if (!Is255(build))
                bytes.AddRange(BitConverter.GetBytes(0)); // MinActionBarSlot (1.15.9/2.5.6/5.5.4)
            bytes.Add(0xC0); // SuppressMessaging + TraitGrantedByAura bits
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // LearnedSpellInfo bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x3E, 0x3C), V550SpellHandler.HandleLearnedSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSupercededSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // LearnedSpellInfo bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x3D, 0x3B), V550SpellHandler.HandleSupercededSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUnlearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // UnlearnedSpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0xC0); // SuppressMessaging + TraitGrantedByAura bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x3F, 0x3D), V550SpellHandler.HandleUnlearnedSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetLearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(0)); // Spell ID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x40, 0x3E), V550SpellHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetUnlearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(0)); // Spell ID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x41, 0x3F), V550SpellHandler.HandlePetSpellsLearnedRemoved);
        }
    }
}
