using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V440PetHandler = WowPacketParserModule.V4_4_0_54481.Parsers.PetHandler;
using V550PetHandler = WowPacketParserModule.V5_5_0_61735.Parsers.PetHandler;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V11561158PetValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_6_58797);
            yield return new TestCaseData(ClientVersionBuild.V1_15_6_59415);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_60141);
            yield return new TestCaseData(ClientVersionBuild.V1_15_7_63696);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
        }

        private static IEnumerable<TestCaseData> StateSplitBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_64057);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_64130);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_64272);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_64344);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_64858);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_64907);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_65300);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_65888);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_65989);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66129);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564);
        }

        private static bool UsesV55Handlers(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V1_15_7_62797;
        }

        private static int ModeOpcode(ClientVersionBuild build)
        {
            if (build >= ClientVersionBuild.V1_15_8_63829)
                return 0x3A001F;
            if (build >= ClientVersionBuild.V1_15_7_60000)
                return 0x3C001F;
            return 0x3B001F;
        }

        private static int LearnedOpcode(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V1_15_7_60000 && build < ClientVersionBuild.V1_15_8_63829
                ? 0x52003E
                : 0x51003E;
        }

        private static int UnlearnedOpcode(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V1_15_7_60000 && build < ClientVersionBuild.V1_15_8_63829
                ? 0x52003F
                : 0x51003F;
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

        [TestCaseSource(nameof(StateSplitBuilds))]
        public void TestPetActionSound1158(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetSound",
                Opcode.SMSG_PET_ACTION_SOUND), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // Action
            int opcode = build >= ClientVersionBuild.V1_15_8_64344 ? 0x3A0143 : 0x3A0142;
            AssertParsed(build, opcode, bytes.ToArray(), V550PetHandler.HandlePetSound);
        }

        [TestCaseSource(nameof(StateSplitBuilds))]
        public void TestPetDismissSound1158(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetDismissSound",
                Opcode.SMSG_PET_DISMISS_SOUND), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(11)); // CreatureDisplayInfoID
            bytes.AddRange(BitConverter.GetBytes(1.5f));
            bytes.AddRange(BitConverter.GetBytes(2.5f));
            bytes.AddRange(BitConverter.GetBytes(3.5f));
            int opcode = build >= ClientVersionBuild.V1_15_8_64344 ? 0x3A0144 : 0x3A0143;
            AssertParsed(build, opcode, bytes.ToArray(), V550PetHandler.HandlePetDismissSound);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetMode(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.Add(6); // CommandState
            bytes.Add(1); // Flag
            bytes.Add(2); // ReactState
            if (UsesV55Handlers(build))
            {
                Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetMode",
                    Opcode.SMSG_PET_MODE), Is.True);
                var packet = new Packet(bytes.ToArray(), ModeOpcode(build), DateTime.UtcNow,
                    Direction.ServerToClient, 0, new StringBuilder(), "test");
                V550PetHandler.HandlePetMode(packet);
                Assert.That(packet.Position, Is.EqualTo(bytes.Count));
                Assert.That(packet.Writer.ToString(), Does.Contain("Flag: 1"));
            }
            else
            {
                Assert.That(HasRegisteredParser(typeof(V440PetHandler), "HandlePetMode",
                    Opcode.SMSG_PET_MODE), Is.True);
                var writer = new StringBuilder();
                ClientLocale.SetLocale("enUS");
                var packet = new Packet(bytes.ToArray(), ModeOpcode(build), DateTime.UtcNow,
                    Direction.ServerToClient, 0, writer, "test");
                V440PetHandler.HandlePetMode(packet);
                Assert.That(packet.Position, Is.EqualTo(bytes.Count));
                Assert.That(writer.ToString(), Does.Contain("Flag: 1"));
            }
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetLearnedSpells(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // Count
            bytes.AddRange(BitConverter.GetBytes(11)); // SpellID 1
            bytes.AddRange(BitConverter.GetBytes(22)); // SpellID 2
            if (UsesV55Handlers(build))
            {
                Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandlePetSpellsLearnedRemoved",
                    Opcode.SMSG_PET_LEARNED_SPELLS), Is.True);
                AssertParsed(build, LearnedOpcode(build), bytes.ToArray(), V550SpellHandler.HandlePetSpellsLearnedRemoved);
            }
            else
            {
                Assert.That(HasRegisteredParser(typeof(V440PetHandler), "HandlePetSpellsLearnedRemoved",
                    Opcode.SMSG_PET_LEARNED_SPELLS), Is.True);
                AssertParsed(build, LearnedOpcode(build), bytes.ToArray(), V440PetHandler.HandlePetSpellsLearnedRemoved);
            }
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetUnlearnedSpells(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.AddRange(BitConverter.GetBytes(33)); // SpellID 1
            if (UsesV55Handlers(build))
            {
                Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandlePetSpellsLearnedRemoved",
                    Opcode.SMSG_PET_UNLEARNED_SPELLS), Is.True);
                AssertParsed(build, UnlearnedOpcode(build), bytes.ToArray(), V550SpellHandler.HandlePetSpellsLearnedRemoved);
            }
            else
            {
                Assert.That(HasRegisteredParser(typeof(V440PetHandler), "HandlePetSpellsLearnedRemoved",
                    Opcode.SMSG_PET_UNLEARNED_SPELLS), Is.True);
                AssertParsed(build, UnlearnedOpcode(build), bytes.ToArray(), V440PetHandler.HandlePetSpellsLearnedRemoved);
            }
        }
    }
}
