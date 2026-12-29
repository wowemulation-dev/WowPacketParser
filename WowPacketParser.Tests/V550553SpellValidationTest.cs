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
    public class V550553SpellValidationTest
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

        private static int Opcode(ClientVersionBuild build, int mopOpcode, int laterOpcode)
        {
            return build >= ClientVersionBuild.V5_5_1_63311 ? laterOpcode : mopOpcode;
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
        public void TestSpellCategoryCooldown(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Category
            bytes.AddRange(BitConverter.GetBytes(0)); // Unk1
            bytes.AddRange(BitConverter.GetBytes(0f)); // Unk2
            bytes.Add(0); // Unk3 bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520006, 0x510006), V550SpellHandler.HandleSpellCategoryCooldown);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellCooldown(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.Add(0); // Flags
            bytes.AddRange(BitConverter.GetBytes(1)); // Count
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // ForcedCooldown
            bytes.AddRange(BitConverter.GetBytes(0f)); // ModRate
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520005, 0x510005), V550SpellHandler.HandleSpellCooldown);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellDispelLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // IsSteal/IsBreak bits
            bytes.AddRange(new byte[2]); // Target PackedGuid128
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // DispelledBySpellID
            bytes.AddRange(BitConverter.GetBytes(1)); // DispelCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // Harmful/HasRolled/HasNeeded bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520007, 0x510007), V550SpellHandler.HandleSpellDispelLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellInterruptLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.AddRange(new byte[2]); // Victim PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // InterruptedSpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52000D, 0x51000D), V550CombatLogHandler.HandleSpellInterruptLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAuraPointsDepleted(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Unit PackedGuid128
            bytes.AddRange(BitConverter.GetBytes((ushort)0)); // Slot
            bytes.Add(0); // EffectIndex
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520012, 0x510012), V550SpellHandler.HandleAuraPointsDepleted);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestDispelFailed(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.AddRange(new byte[2]); // Victim PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(1)); // FailedSpellsCount
            bytes.AddRange(BitConverter.GetBytes(0)); // FailedSpellID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52001F, 0x51001F), V550SpellHandler.HandleDispelFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellInstakillLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Target PackedGuid128
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520022, 0x510022), V550CombatLogHandler.HandleSpellInstakillLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellChannelStart(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellXSpellVisual
            bytes.AddRange(BitConverter.GetBytes(0)); // ChannelDuration
            bytes.Add(0); // HasInterruptImmunities/HasHealPrediction bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520023, 0x510023), V550CombatLogHandler.HandleSpellChannelStart);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellChannelUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // TimeRemaining
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520024, 0x510024), V550SpellHandler.HandleSpellChannelUpdate);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellPrepare(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], Opcode(build, 0x520027, 0x510027), V550SpellHandler.SpellPrepare);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellDelayed(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster
            bytes.AddRange(BitConverter.GetBytes(0)); // ActualDelay
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52002E, 0x51002E), V550SpellHandler.HandleSpellDelayed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellFailure(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterUnit
            bytes.AddRange(new byte[2]); // CastID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellXSpellVisual
            bytes.AddRange(BitConverter.GetBytes((short)0)); // Reason
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520042, 0x510042), V550SpellHandler.HandleSpellFailure);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellFailedOther(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterUnit
            bytes.AddRange(new byte[2]); // CastID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellXSpellVisual
            bytes.Add(0); // Reason
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520044, 0x510044), V550SpellHandler.HandleSpellFailedOther);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCastFailed(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CastID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellXSpellVisual
            bytes.AddRange(BitConverter.GetBytes(0)); // Reason
            bytes.AddRange(BitConverter.GetBytes(0)); // FailedArg1
            bytes.AddRange(BitConverter.GetBytes(0)); // FailedArg2
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520046, 0x510046), V550SpellHandler.HandleCastFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetCastFailed(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CastID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // Reason
            bytes.AddRange(BitConverter.GetBytes(0)); // FailedArg1
            bytes.AddRange(BitConverter.GetBytes(0)); // FailedArg2
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x520047, 0x510047), V550SpellHandler.HandlePetCastFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestResyncRunes(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Start
            bytes.Add(0); // Count
            bytes.AddRange(BitConverter.GetBytes(1)); // CooldownCount
            bytes.Add(0); // Cooldown
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52004E, 0x51004E), V550SpellHandler.HandleResyncRunes);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestConvertRune(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Start
            bytes.Add(0); // Count
            bytes.AddRange(BitConverter.GetBytes(1)); // CooldownCount
            bytes.Add(0); // Cooldown
            bytes.AddRange(BitConverter.GetBytes(0)); // Index
            bytes.AddRange(BitConverter.GetBytes(0)); // Rune
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x52004F, 0x51004F), V550SpellHandler.HandleConvertRune);
        }
    }
}
