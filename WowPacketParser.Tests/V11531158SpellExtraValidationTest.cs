using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V440SpellHandler = WowPacketParserModule.V4_4_0_54481.Parsers.SpellHandler;
using V440CombatLogHandler = WowPacketParserModule.V4_4_0_54481.Parsers.CombatLogHandler;
using V440PetHandler = WowPacketParserModule.V4_4_0_54481.Parsers.PetHandler;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;
using V550CombatLogHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CombatLogHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V11531158SpellExtraValidationTest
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

        private static bool UseV440(ClientVersionBuild build)
        {
            return build < ClientVersionBuild.V1_15_7_62797;
        }

        private static int Opcode(ClientVersionBuild build, int oldOpcode, int newOpcode)
        {
            if (build < ClientVersionBuild.V1_15_5_57638)
                return oldOpcode;
            if (build >= ClientVersionBuild.V1_15_7_60000 && build < ClientVersionBuild.V1_15_8_63829)
                return 0x520000 | (newOpcode - 0x510000);
            return newOpcode;
        }

        private static Action<Packet> Handler(ClientVersionBuild build, Action<Packet> v440, Action<Packet> v550)
        {
            return UseV440(build) ? v440 : v550;
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_3_55515);
            yield return new TestCaseData(ClientVersionBuild.V1_15_3_56626);
            yield return new TestCaseData(ClientVersionBuild.V1_15_4_56738);
            yield return new TestCaseData(ClientVersionBuild.V1_15_4_57134);
            yield return new TestCaseData(ClientVersionBuild.V1_15_5_57638);
            yield return new TestCaseData(ClientVersionBuild.V1_15_5_58555);
            yield return new TestCaseData(ClientVersionBuild.V1_15_6_58797);
            yield return new TestCaseData(ClientVersionBuild.V1_15_6_59415);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_60141);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_61582);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_62797);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_63696);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestActiveGlyphs(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // GlyphsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes((ushort)0)); // GlyphID
            bytes.Add(0); // IsFullUpdate bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C53, 0x510043), Handler(build, V440SpellHandler.HandleActiveGlyphs, V550SpellHandler.HandleActiveGlyphs));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetFlatSpellModifier(ClientVersionBuild build)
        {
            var bytes = BuildSpellModifierPacket();
            AssertParsed(build, bytes, Opcode(build, 0x2C35, 0x510025), Handler(build, V440SpellHandler.HandleSetSpellModifierFlat, V550CombatLogHandler.HandleSetSpellModifierFlat));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetPctSpellModifier(ClientVersionBuild build)
        {
            var bytes = BuildSpellModifierPacket();
            AssertParsed(build, bytes, Opcode(build, 0x2C36, 0x510026), Handler(build, V440SpellHandler.HandleSetSpellModifierFlat, V550CombatLogHandler.HandleSetSpellModifierFlat));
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
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C29, 0x510019), Handler(build, V440SpellHandler.HandleSendKnownSpells, V550SpellHandler.HandleSendKnownSpells));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendUnlearnSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // UnlearnSpellsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // KnownSpellId
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C2D, 0x51001D), Handler(build, V440SpellHandler.HandleSendUnlearnSpells, V550SpellHandler.HandleSendUnlearnSpells));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendSpellHistory(ClientVersionBuild build)
        {
            var bytes = BuildSpellHistoryPacket();
            AssertParsed(build, bytes, Opcode(build, 0x2C2A, 0x51001A), Handler(build, V440SpellHandler.HandleSendSpellHistory, V550SpellHandler.HandleSendSpellHistory));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRefreshSpellHistory(ClientVersionBuild build)
        {
            var bytes = BuildSpellHistoryPacket();
            AssertParsed(build, bytes, Opcode(build, 0x2C2B, 0x51001B), Handler(build, V440SpellHandler.HandleSendSpellHistory, V550SpellHandler.HandleSendSpellHistory));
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
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C4C, 0x51003C), Handler(build, V440SpellHandler.HandleLearnedSpells, V550SpellHandler.HandleLearnedSpells));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSupercededSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // LearnedSpellInfo bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C4B, 0x51003B), Handler(build, V440SpellHandler.HandleSupercededSpells, V550SpellHandler.HandleSupercededSpells));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUnlearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // UnlearnedSpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // SuppressMessaging bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C4D, 0x51003D), Handler(build, V440SpellHandler.HandleUnlearnedSpells, V550SpellHandler.HandleUnlearnedSpells));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetLearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(0)); // Spell ID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C4E, 0x51003E), Handler(build, V440PetHandler.HandlePetSpellsLearnedRemoved, V550SpellHandler.HandlePetSpellsLearnedRemoved));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetUnlearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(0)); // Spell ID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x2C4F, 0x51003F), Handler(build, V440PetHandler.HandlePetSpellsLearnedRemoved, V550SpellHandler.HandlePetSpellsLearnedRemoved));
        }
    }
}
