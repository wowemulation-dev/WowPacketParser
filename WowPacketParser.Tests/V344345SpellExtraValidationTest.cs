using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V340SpellHandler = WowPacketParserModule.V3_4_0_45166.Parsers.SpellHandler;
using V340PetHandler = WowPacketParserModule.V3_4_0_45166.Parsers.PetHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V344345SpellExtraValidationTest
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

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_59817);
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_61581);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_61815);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_63697);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestActiveGlyphs(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // GlyphsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes((ushort)0)); // GlyphID
            bytes.Add(0); // IsFullUpdate bit
            AssertParsed(build, bytes.ToArray(), 0x520043, V340SpellHandler.HandleActiveGlyphs);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetFlatSpellModifier(ClientVersionBuild build)
        {
            var bytes = BuildSpellModifierPacket();
            AssertParsed(build, bytes, 0x520025, V340SpellHandler.HandleSetSpellModifierFlat);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetPctSpellModifier(ClientVersionBuild build)
        {
            var bytes = BuildSpellModifierPacket();
            AssertParsed(build, bytes, 0x520026, V340SpellHandler.HandleSetSpellModifierFlat);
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
            AssertParsed(build, bytes.ToArray(), 0x520019, V340SpellHandler.HandleSendKnownSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendUnlearnSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // UnlearnSpellsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // KnownSpellId
            AssertParsed(build, bytes.ToArray(), 0x52001D, V340SpellHandler.HandleSendUnlearnSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendSpellHistory(ClientVersionBuild build)
        {
            var bytes = BuildSpellHistoryPacket();
            AssertParsed(build, bytes, 0x52001A, V340SpellHandler.HandleSendSpellHistory);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRefreshSpellHistory(ClientVersionBuild build)
        {
            var bytes = BuildSpellHistoryPacket();
            AssertParsed(build, bytes, 0x52001B, V340SpellHandler.HandleSendSpellHistory);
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
            AssertParsed(build, bytes.ToArray(), 0x52003C, V340SpellHandler.HandleLearnedSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSupercededSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // LearnedSpellInfo bits
            AssertParsed(build, bytes.ToArray(), 0x52003B, V340SpellHandler.HandleSupercededSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestUnlearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // UnlearnedSpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // SuppressMessaging bit
            AssertParsed(build, bytes.ToArray(), 0x52003D, V340SpellHandler.HandleUnlearnedSpells);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetLearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(0)); // Spell ID
            AssertParsed(build, bytes.ToArray(), 0x52003E, V340PetHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetUnlearnedSpells(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(0)); // Spell ID
            AssertParsed(build, bytes.ToArray(), 0x52003F, V340PetHandler.HandlePetSpellsLearnedRemoved);
        }
    }
}
