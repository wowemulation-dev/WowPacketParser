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
    public class V1159255256554SpellLogValidationTest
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

        private static int Opcode(ClientVersionBuild build, int offset)
        {
            return (Is255(build) ? 0x630000 : 0x660000) + offset;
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
        public void TestSpellPeriodicAuraLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // TargetGUID
            bytes.AddRange(new byte[2]); // CasterGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(1)); // PeriodicAuraLogEffectCount
            bytes.Add(0); // HasLogData bit
            bytes.AddRange(new byte[28]); // seven effect int32 fields
            bytes.AddRange(BitConverter.GetBytes(0)); // SupportInfosCount
            bytes.Add(0); // Crit/HasDebugInfo/HasContentTuning bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x08), V550CombatLogHandler.HandleSpellPeriodicAuraLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellEnergizeLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterGUID
            bytes.AddRange(new byte[2]); // TargetGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // Type
            bytes.AddRange(BitConverter.GetBytes(0)); // Amount
            bytes.AddRange(BitConverter.GetBytes(0)); // OverEnergize
            bytes.Add(0); // HasLogData bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x09), V550CombatLogHandler.HandleSpellEnergizeLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellHealLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // TargetGUID
            bytes.AddRange(new byte[2]); // CasterGUID
            bytes.AddRange(new byte[20]); // SpellID, Health, OriginalHeal, OverHeal, Absorbed
            bytes.Add(0); // Crit/HasCritRollMade/HasCritRollNeeded/HasLogData/HasContentTuning bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x0A), V550CombatLogHandler.HandleSpellHealLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellAbsorbLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Attacker
            bytes.AddRange(new byte[2]); // Victim
            bytes.AddRange(BitConverter.GetBytes(0)); // AbsorbedSpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // AbsorbSpellID
            bytes.AddRange(new byte[2]); // Caster
            bytes.AddRange(BitConverter.GetBytes(0)); // Absorbed
            bytes.AddRange(BitConverter.GetBytes(0)); // OriginalDamage
            bytes.Add(0); // Crit/HasLogData bits
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x0C), V550CombatLogHandler.HandleSpellAbsorbLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestEnvironmentalDamageLog(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Victim
            bytes.Add(0); // Type
            bytes.AddRange(new byte[12]); // Amount, Resisted, Absorbed
            bytes.Add(0); // HasLogData bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x0E), V550CombatLogHandler.HandleEnvirenmentalDamageLog);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestClearCooldowns(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellCount
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // IsPet bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x15), V550SpellHandler.HandleClearCooldowns);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestClearAllSpellCharges(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0 }, Opcode(build, 0x16), V550SpellHandler.HandleClearAllSpellCharges);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestClearSpellCharges(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Category
            bytes.Add(0); // IsPet bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x17), V550SpellHandler.HandleClearSpellCharges);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSetSpellCharges(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Category
            bytes.AddRange(BitConverter.GetBytes(0)); // RecoveryTime
            bytes.Add(0); // ConsumedCharges
            bytes.AddRange(BitConverter.GetBytes(0f)); // ChargeModRate
            bytes.Add(0); // IsPet bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x18), V550SpellHandler.HandleSetSpellCharges);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSendSpellCharges(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // SpellChargeEntryCount
            bytes.AddRange(BitConverter.GetBytes(0)); // Category
            bytes.AddRange(BitConverter.GetBytes(0)); // NextRecoveryTime
            bytes.AddRange(BitConverter.GetBytes(0f)); // ChargeModRate
            bytes.Add(0); // ConsumedCharges
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x1C), V550SpellHandler.HandleSendSpellCharges);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellOrDamageImmune(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterGUID
            bytes.AddRange(new byte[2]); // VictimGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpellID
            bytes.Add(0); // IsPeriodic / UnkBit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x1E), V550CombatLogHandler.HandleSpellOrDamageImmune);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestSpellDamageShield(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Attacker
            bytes.AddRange(new byte[2]); // Defender
            bytes.AddRange(new byte[24]); // SpellID, TotalDamage, OriginalDamage, OverKill, SchoolMask, LogAbsorbed
            bytes.Add(0); // HasLogData bit
            AssertParsed(build, bytes.ToArray(), Opcode(build, 0x20), V550CombatLogHandler.ReadSpellDamageShield);
        }
    }
}
