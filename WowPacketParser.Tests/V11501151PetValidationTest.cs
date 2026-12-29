using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V340PetHandler = WowPacketParserModule.V3_4_0_45166.Parsers.PetHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V11501151PetValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_0_52146);
            yield return new TestCaseData(ClientVersionBuild.V1_15_0_52610);
            yield return new TestCaseData(ClientVersionBuild.V1_15_1_53181);
            yield return new TestCaseData(ClientVersionBuild.V1_15_1_53623);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_54029);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_54067);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_54092);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_54262);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_55140);
        }

        private static int PetSoundOpcode(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V1_15_2_54029 && build < ClientVersionBuild.V1_15_3_55515
                ? 0x26A2
                : 0x26A0;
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
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetSound",
                Opcode.SMSG_PET_ACTION_SOUND), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // Action
            AssertParsed(build, PetSoundOpcode(build), bytes.ToArray(), V340PetHandler.HandlePetSound);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetLearnedSpells(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetSpellsLearnedRemoved",
                Opcode.SMSG_PET_LEARNED_SPELLS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // Count
            bytes.AddRange(BitConverter.GetBytes(11)); // SpellID 1
            bytes.AddRange(BitConverter.GetBytes(22)); // SpellID 2
            AssertParsed(build, 0x2C4E, bytes.ToArray(), V340PetHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetUnlearnedSpells(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetSpellsLearnedRemoved",
                Opcode.SMSG_PET_UNLEARNED_SPELLS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.AddRange(BitConverter.GetBytes(33)); // SpellID 1
            AssertParsed(build, 0x2C4F, bytes.ToArray(), V340PetHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetMode(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetMode343",
                Opcode.SMSG_PET_MODE), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.AddRange(BitConverter.GetBytes((ushort)0x0102)); // PetModeAndOrders
            bytes.Add(3); // ReactState
            AssertParsed(build, 0x2588, bytes.ToArray(), V340PetHandler.HandlePetMode343);
        }
    }
}
