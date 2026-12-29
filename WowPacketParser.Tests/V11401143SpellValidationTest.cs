using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V251SpellHandler = WowPacketParserModule.V2_5_1_38707.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V11401143SpellValidationTest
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
            yield return new TestCaseData(ClientVersionBuild.V1_14_0_40347);
            yield return new TestCaseData(ClientVersionBuild.V1_14_0_40618);
            yield return new TestCaseData(ClientVersionBuild.V1_14_1_40962);
            yield return new TestCaseData(ClientVersionBuild.V1_14_1_42032);
            yield return new TestCaseData(ClientVersionBuild.V1_14_2_42214);
            yield return new TestCaseData(ClientVersionBuild.V1_14_2_42597);
            yield return new TestCaseData(ClientVersionBuild.V1_14_3_43154);
            yield return new TestCaseData(ClientVersionBuild.V1_14_3_49821);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCategoryCooldown(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Count
            bytes.AddRange(BitConverter.GetBytes(0)); // CategoryCooldown
            bytes.AddRange(BitConverter.GetBytes(0)); // Cooldown
            AssertParsed(build, bytes.ToArray(), 0x2C16, V251SpellHandler.HandleCategoryCooldown);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellCategoryCooldown(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Category
            bytes.AddRange(BitConverter.GetBytes(0)); // Unk1
            bytes.AddRange(BitConverter.GetBytes(0f)); // Unk2
            bytes.Add(0); // Unk3 bit
            AssertParsed(build, bytes.ToArray(), 0x2C17, V251SpellHandler.HandleSpellCategoryCooldown);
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
            AssertParsed(build, bytes.ToArray(), 0x2C15, V251SpellHandler.HandleSpellCooldown);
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
            AssertParsed(build, bytes.ToArray(), 0x2C1A, V251SpellHandler.HandleSpellDispelLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellInterruptLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.AddRange(new byte[2]); // Victim PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // InterruptedSpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            AssertParsed(build, bytes.ToArray(), 0x2C20, V251SpellHandler.HandleSpellInterruptLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestAuraPointsDepleted(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0, 0 }, 0x2C23, V251SpellHandler.HandleAuraPointsDepleted);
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
            AssertParsed(build, bytes.ToArray(), 0x2C30, V251SpellHandler.HandleDispelFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellInstakillLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Target PackedGuid128
            bytes.AddRange(new byte[2]); // Caster PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            AssertParsed(build, bytes.ToArray(), 0x2C33, V251SpellHandler.HandleSpellInstakillLog);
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
            AssertParsed(build, bytes.ToArray(), 0x2C34, V251SpellHandler.HandleSpellChannelStart);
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
            bytes.Add(0); // Type (byte in 1.14.x)
            bytes.AddRange(new byte[2]); // BeaconGUID
            AssertParsed(build, bytes.ToArray(), 0x2C34, V251SpellHandler.HandleSpellChannelStart);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellChannelUpdate(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // TimeRemaining
            AssertParsed(build, bytes.ToArray(), 0x2C35, V251SpellHandler.HandleSpellChannelUpdate);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellPrepare(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x2C38, V251SpellHandler.SpellPrepare);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellDelayed(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster
            bytes.AddRange(BitConverter.GetBytes(0)); // ActualDelay
            AssertParsed(build, bytes.ToArray(), 0x2C3F, V251SpellHandler.HandleSpellDelayed);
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
            AssertParsed(build, bytes.ToArray(), 0x2C53, V251SpellHandler.HandleSpellFailure);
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
            AssertParsed(build, bytes.ToArray(), 0x2C55, V251SpellHandler.HandleSpellFailedOther);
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
            AssertParsed(build, bytes.ToArray(), 0x2C57, V251SpellHandler.HandleCastFailed);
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
            AssertParsed(build, bytes.ToArray(), 0x2C58, V251SpellHandler.HandlePetCastFailed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestResyncRunes(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // Start
            bytes.Add(0); // Count
            bytes.AddRange(BitConverter.GetBytes(1)); // CooldownCount
            bytes.Add(0); // Cooldown
            AssertParsed(build, bytes.ToArray(), 0x2C5F, V251SpellHandler.HandleResyncRunes);
        }
    }
}
