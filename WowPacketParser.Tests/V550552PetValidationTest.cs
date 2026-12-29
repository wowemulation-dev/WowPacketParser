using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550PetHandler = WowPacketParserModule.V5_5_0_61735.Parsers.PetHandler;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550552PetValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_62959);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63311);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63698);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64481);
        }

        private static IEnumerable<TestCaseData> UInt32SchemaBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802, 0x3A0156, 0x3A01EC);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_67509, 0x3A0156, 0x3A01EC);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032, 0x460160, 0x4601F7);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829, 0x3A0155, 0x3A01EB);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564, 0x3A0156, 0x3A01EC);
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722, 0x460160, 0x4601F7);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502, 0x460160, 0x4601F7);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006, 0x460160, 0x4601F7);
        }

        private static IEnumerable<TestCaseData> TargetBoundsBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static int OpcodeFor(ClientVersionBuild build, int v550, int v551, int v552)
        {
            if (build >= ClientVersionBuild.V5_5_2_64068)
                return v552;
            if (build >= ClientVersionBuild.V5_5_1_63311)
                return v551;
            return v550;
        }

        private static void AssertParsed(ClientVersionBuild build, int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static bool HasRegisteredParser(Type type, string methodName, Opcode opcode)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetActionSound(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetSound",
                Opcode.SMSG_PET_ACTION_SOUND), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // Action
            AssertParsed(build, OpcodeFor(build, 0x3C013F, 0x3A0142, 0x3A0143), bytes.ToArray(), V550PetHandler.HandlePetSound);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetLearnedSpells(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandlePetSpellsLearnedRemoved",
                Opcode.SMSG_PET_LEARNED_SPELLS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // Count
            bytes.AddRange(BitConverter.GetBytes(11)); // SpellID 1
            bytes.AddRange(BitConverter.GetBytes(22)); // SpellID 2
            AssertParsed(build, OpcodeFor(build, 0x52003E, 0x51003E, 0x51003E), bytes.ToArray(), V550SpellHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetUnlearnedSpells(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandlePetSpellsLearnedRemoved",
                Opcode.SMSG_PET_UNLEARNED_SPELLS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.AddRange(BitConverter.GetBytes(33)); // SpellID 1
            AssertParsed(build, OpcodeFor(build, 0x52003F, 0x51003F, 0x51003F), bytes.ToArray(), V550SpellHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetMode(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetMode",
                Opcode.SMSG_PET_MODE), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.Add(6); // CommandState
            bytes.Add(1); // Flag
            bytes.Add(2); // ReactState
            AssertParsed(build, OpcodeFor(build, 0x3C001F, 0x3A001F, 0x3A001F), bytes.ToArray(), V550PetHandler.HandlePetMode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetTameFailureByteResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetTameFailure",
                Opcode.SMSG_PET_TAME_FAILURE), Is.True);
            AssertParsed(build, 0x3A0156, new byte[] { 1 }, V550PetHandler.HandlePetTameFailure);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetActionFeedbackByteResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetActionFeedback",
                Opcode.SMSG_PET_ACTION_FEEDBACK), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42)); // SpellID
            bytes.Add(2); // Response
            AssertParsed(build, 0x3A01EC, bytes.ToArray(), V550PetHandler.HandlePetActionFeedback);
        }

        [TestCaseSource(nameof(UInt32SchemaBuilds))]
        public void TestPetTameFailureUInt32Reason(ClientVersionBuild build, int tameOpcode, int feedbackOpcode)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetTameFailure",
                Opcode.SMSG_PET_TAME_FAILURE), Is.True);
            AssertParsed(build, tameOpcode, BitConverter.GetBytes(1u), V550PetHandler.HandlePetTameFailure);
        }

        [TestCaseSource(nameof(UInt32SchemaBuilds))]
        public void TestPetActionFeedbackUInt32Response(ClientVersionBuild build, int tameOpcode, int feedbackOpcode)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetActionFeedback",
                Opcode.SMSG_PET_ACTION_FEEDBACK), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(2u)); // Response
            AssertParsed(build, feedbackOpcode, bytes.ToArray(), V550PetHandler.HandlePetActionFeedback);
        }

        [TestCaseSource(nameof(TargetBoundsBuilds))]
        public void TestTargetPetNewlyTamed(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // zero PackedGuid128
            bytes.Add(0x80); // SuppressLevelUpAnim bit
            AssertParsed(build, 0x46001E, bytes.ToArray(), V550PetHandler.HandlePetNewlyTamed);
        }

        [TestCaseSource(nameof(TargetBoundsBuilds))]
        public void TestTargetPetMode(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.Add(6); // CommandState
            bytes.Add(1); // Flag
            bytes.Add(2); // ReactState
            AssertParsed(build, 0x46001F, bytes.ToArray(), V550PetHandler.HandlePetMode);
        }

        [TestCaseSource(nameof(TargetBoundsBuilds))]
        public void TestTargetPetStableResult(ClientVersionBuild build)
        {
            AssertParsed(build, 0x46002B, BitConverter.GetBytes(2u), V550PetHandler.HandlePetStableResult);
        }

        [TestCaseSource(nameof(TargetBoundsBuilds))]
        public void TestTargetPetActionSound(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // Action
            AssertParsed(build, 0x46014D, bytes.ToArray(), V550PetHandler.HandlePetSound);
        }

        [TestCaseSource(nameof(TargetBoundsBuilds))]
        public void TestTargetPetDismissSound(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(11)); // CreatureDisplayInfoID
            bytes.AddRange(BitConverter.GetBytes(1.5f));
            bytes.AddRange(BitConverter.GetBytes(2.5f));
            bytes.AddRange(BitConverter.GetBytes(3.5f));
            AssertParsed(build, 0x46014E, bytes.ToArray(), V550PetHandler.HandlePetDismissSound);
        }

        [TestCaseSource(nameof(TargetBoundsBuilds))]
        public void TestTargetPetGuids(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // Count
            bytes.AddRange(new byte[2]); // PetGUID 1
            bytes.AddRange(new byte[2]); // PetGUID 2
            AssertParsed(build, 0x4601B2, bytes.ToArray(), V550PetHandler.HandlePetGuids);
        }
    }
}
