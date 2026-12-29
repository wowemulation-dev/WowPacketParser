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
    public class V550553SpellExtraValidationTest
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
            return build >= ClientVersionBuild.V5_5_1_63311 ? newOpcode : oldOpcode;
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_62959);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63311);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63698);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64481);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_67509);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestActiveGlyphs(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // GlyphsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes((ushort)0)); // GlyphID
            bytes.Add(0); // IsFullUpdate bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520043, 0x510043), V550SpellHandler.HandleActiveGlyphs);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetFlatSpellModifier(ClientVersionBuild build)
        {
            var bytes = BuildSpellModifierPacket();
            AssertParsed(build, bytes, Opcode(build, 0x520025, 0x510025), V550CombatLogHandler.HandleSetSpellModifierFlat);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetPctSpellModifier(ClientVersionBuild build)
        {
            var bytes = BuildSpellModifierPacket();
            AssertParsed(build, bytes, Opcode(build, 0x520026, 0x510026), V550CombatLogHandler.HandleSetSpellModifierFlat);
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
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520019, 0x510019), V550SpellHandler.HandleSendKnownSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendUnlearnSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // UnlearnSpellsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // KnownSpellId
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52001D, 0x51001D), V550SpellHandler.HandleSendUnlearnSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendSpellHistory(ClientVersionBuild build)
        {
            var bytes = BuildSpellHistoryPacket();
            AssertParsed(build, bytes, Opcode(build, 0x52001A, 0x51001A), V550SpellHandler.HandleSendSpellHistory);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRefreshSpellHistory(ClientVersionBuild build)
        {
            var bytes = BuildSpellHistoryPacket();
            AssertParsed(build, bytes, Opcode(build, 0x52001B, 0x51001B), V550SpellHandler.HandleSendSpellHistory);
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
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52003C, 0x51003C), V550SpellHandler.HandleLearnedSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSupercededSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // LearnedSpellInfo bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52003B, 0x51003B), V550SpellHandler.HandleSupercededSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUnlearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // UnlearnedSpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // SuppressMessaging bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52003D, 0x51003D), V550SpellHandler.HandleUnlearnedSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetLearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(0)); // Spell ID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52003E, 0x51003E), V550SpellHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetUnlearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(0)); // Spell ID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52003F, 0x51003F), V550SpellHandler.HandlePetSpellsLearnedRemoved);
        }
    }
}
