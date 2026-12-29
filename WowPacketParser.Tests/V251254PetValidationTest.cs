using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V251PetHandler = WowPacketParserModule.V2_5_1_38835.Parsers.PetHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V251254PetValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V2_5_1_38644);
            yield return new TestCaseData(ClientVersionBuild.V2_5_1_39640);
            yield return new TestCaseData(ClientVersionBuild.V2_5_2_39926);
            yield return new TestCaseData(ClientVersionBuild.V2_5_2_41510);
            yield return new TestCaseData(ClientVersionBuild.V2_5_3_41812);
            yield return new TestCaseData(ClientVersionBuild.V2_5_3_42598);
            yield return new TestCaseData(ClientVersionBuild.V2_5_4_42800);
            yield return new TestCaseData(ClientVersionBuild.V2_5_4_44833);
        }

        private static int SoundOpcode(ClientVersionBuild build)
        {
            switch (build)
            {
                case ClientVersionBuild.V2_5_2_39926:
                case ClientVersionBuild.V2_5_2_41510:
                    return 0x2697;
                case ClientVersionBuild.V2_5_3_41812:
                case ClientVersionBuild.V2_5_3_42598:
                    return 0x2699;
                default:
                    return 0x269B;
            }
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
            Assert.That(HasRegisteredParser(typeof(V251PetHandler), "HandlePetSound",
                Opcode.SMSG_PET_ACTION_SOUND), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // Action
            AssertParsed(build, SoundOpcode(build), bytes.ToArray(), V251PetHandler.HandlePetSound);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetLearnedSpells(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V251PetHandler), "HandlePetSpellsLearnedRemoved",
                Opcode.SMSG_PET_LEARNED_SPELLS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // Count
            bytes.AddRange(BitConverter.GetBytes(11)); // SpellID 1
            bytes.AddRange(BitConverter.GetBytes(22)); // SpellID 2
            AssertParsed(build, 0x2C4F, bytes.ToArray(), V251PetHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetUnlearnedSpells(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V251PetHandler), "HandlePetSpellsLearnedRemoved",
                Opcode.SMSG_PET_UNLEARNED_SPELLS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.AddRange(BitConverter.GetBytes(33)); // SpellID 1
            AssertParsed(build, 0x2C50, bytes.ToArray(), V251PetHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetMode(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V251PetHandler), "HandlePetMode",
                Opcode.SMSG_PET_MODE), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.AddRange(BitConverter.GetBytes((ushort)0x0102)); // PetModeAndOrders
            bytes.Add(3); // ReactState
            AssertParsed(build, 0x258C, bytes.ToArray(), V251PetHandler.HandlePetMode);
        }
    }
}
