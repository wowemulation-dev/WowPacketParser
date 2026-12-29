using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V340SpellHandler = WowPacketParserModule.V3_4_0_45166.Parsers.SpellHandler;
using V340CombatLogHandler = WowPacketParserModule.V3_4_0_45166.Parsers.CombatLogHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V11501152SpellValidationTest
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
            yield return new TestCaseData(ClientVersionBuild.V1_15_0_52146);
            yield return new TestCaseData(ClientVersionBuild.V1_15_0_52610);
            yield return new TestCaseData(ClientVersionBuild.V1_15_1_53181);
            yield return new TestCaseData(ClientVersionBuild.V1_15_1_53623);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_54262);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_55140);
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
            AssertParsed(build, bytes.ToArray(), 0x2C15, V340SpellHandler.HandleSpellCooldown);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellCategoryCooldown(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Category
            bytes.AddRange(BitConverter.GetBytes(0)); // Unk1
            bytes.AddRange(BitConverter.GetBytes(0f)); // Unk2
            bytes.Add(0); // Unk3 bit
            AssertParsed(build, bytes.ToArray(), 0x2C16, V340SpellHandler.HandleSpellCategoryCooldown);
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
            AssertParsed(build, bytes.ToArray(), 0x2C17, V340SpellHandler.HandleSpellDispelLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellInterruptLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.AddRange(new byte[2]); // Victim PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // InterruptedSpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            AssertParsed(build, bytes.ToArray(), 0x2C1D, V340CombatLogHandler.HandleSpellInterruptLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAuraPointsDepleted(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0, 0 }, 0x2C22, V340SpellHandler.HandleAuraPointsDepleted340);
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
            AssertParsed(build, bytes.ToArray(), 0x2C2F, V340SpellHandler.HandleDispelFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellInstakillLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Target PackedGuid128
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            AssertParsed(build, bytes.ToArray(), 0x2C32, V340CombatLogHandler.HandleSpellInstakillLog);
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
            AssertParsed(build, bytes.ToArray(), 0x2C33, V340SpellHandler.HandleSpellChannelStart);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellChannelStartHealPrediction(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellXSpellVisual
            bytes.AddRange(BitConverter.GetBytes(0)); // ChannelDuration
            bytes.Add(0x40); // HasHealPrediction bit
            bytes.AddRange(new byte[2]); // TargetGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // Points
            bytes.Add(0); // Type (byte in 1.15.0-1.15.2)
            bytes.AddRange(new byte[2]); // BeaconGUID
            AssertParsed(build, bytes.ToArray(), 0x2C33, V340SpellHandler.HandleSpellChannelStart);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellChannelUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // TimeRemaining
            AssertParsed(build, bytes.ToArray(), 0x2C34, V340SpellHandler.HandleSpellChannelUpdate);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellPrepare(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x2C37, V340SpellHandler.SpellPrepare);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellDelayed(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster
            bytes.AddRange(BitConverter.GetBytes(0)); // ActualDelay
            AssertParsed(build, bytes.ToArray(), 0x2C3E, V340SpellHandler.HandleSpellDelayed);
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
            AssertParsed(build, bytes.ToArray(), 0x2C52, V340SpellHandler.HandleSpellFailure);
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
            AssertParsed(build, bytes.ToArray(), 0x2C54, V340SpellHandler.HandleSpellFailedOther);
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
            AssertParsed(build, bytes.ToArray(), 0x2C56, V340SpellHandler.HandleCastFailed);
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
            AssertParsed(build, bytes.ToArray(), 0x2C57, V340SpellHandler.HandlePetCastFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestResyncRunes(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Start
            bytes.Add(0); // Count
            bytes.AddRange(BitConverter.GetBytes(1)); // CooldownCount
            bytes.Add(0); // Cooldown
            AssertParsed(build, bytes.ToArray(), 0x2C5E, V340SpellHandler.HandleResyncRunes);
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
            AssertParsed(build, bytes.ToArray(), 0x2C5F, V340SpellHandler.HandleConvertRune);
        }
    }
}
