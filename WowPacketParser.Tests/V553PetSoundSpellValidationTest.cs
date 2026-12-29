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
    public class V553PetSoundSpellValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_67509);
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
            AssertParsed(build, 0x3A0143, bytes.ToArray(), V550PetHandler.HandlePetSound);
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
            AssertParsed(build, 0x51003E, bytes.ToArray(), V550SpellHandler.HandlePetSpellsLearnedRemoved);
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
            AssertParsed(build, 0x51003F, bytes.ToArray(), V550SpellHandler.HandlePetSpellsLearnedRemoved);
        }
    }
}
