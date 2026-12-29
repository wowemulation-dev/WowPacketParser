using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V554LearnedUnlearnedSpellsSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static void AssertParsed(int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static bool HasRegisteredParser(string methodName, Opcode opcode)
        {
            var method = typeof(V550SpellHandler).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [Test]
        public void TestLearnedSpells()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleLearnedSpells", Opcode.SMSG_LEARNED_SPELLS), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // spellCount
            bytes.AddRange(BitConverter.GetBytes(11u)); // SpecializationID
            bytes.AddRange(BitConverter.GetBytes(3)); // MinActionBarSlot
            bytes.Add(0xC0); // SuppressMessaging bit7, TraitGrantedByAura bit6

            bytes.AddRange(BitConverter.GetBytes(100)); // SpellID
            bytes.Add(0xF0); // IsFavorite, hasEquipable, hasSuperceded, hasTraitDefinition
            bytes.AddRange(BitConverter.GetBytes(4)); // EquipableSpellInvSlot
            bytes.AddRange(BitConverter.GetBytes(200)); // Superceded
            bytes.AddRange(BitConverter.GetBytes(300)); // TraitDefinitionID

            bytes.AddRange(BitConverter.GetBytes(101)); // SpellID
            bytes.Add(0x80); // IsFavorite only

            AssertParsed(0x66003E, bytes.ToArray(), V550SpellHandler.HandleLearnedSpells);
        }

        [Test]
        public void TestUnlearnedSpells()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleUnlearnedSpells", Opcode.SMSG_UNLEARNED_SPELLS), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2)); // UnlearnedSpellCount
            bytes.AddRange(BitConverter.GetBytes(100u)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(101u)); // SpellID
            bytes.Add(0xC0); // SuppressMessaging bit7, TraitGrantedByAura bit6
            AssertParsed(0x66003F, bytes.ToArray(), V550SpellHandler.HandleUnlearnedSpells);
        }

        private static byte[] PetSpells()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // Spell Count
            bytes.AddRange(BitConverter.GetBytes(200)); // Spell ID
            bytes.AddRange(BitConverter.GetBytes(201)); // Spell ID
            return bytes.ToArray();
        }

        [Test]
        public void TestPetLearnedSpells()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandlePetSpellsLearnedRemoved", Opcode.SMSG_PET_LEARNED_SPELLS), Is.True);
            AssertParsed(0x660040, PetSpells(), V550SpellHandler.HandlePetSpellsLearnedRemoved);
        }

        [Test]
        public void TestPetUnlearnedSpells()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandlePetSpellsLearnedRemoved", Opcode.SMSG_PET_UNLEARNED_SPELLS), Is.True);
            AssertParsed(0x660041, PetSpells(), V550SpellHandler.HandlePetSpellsLearnedRemoved);
        }
    }
}
