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
    public class V554SpellFailureRuneSchemaTest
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

        private static List<byte> RuneData(List<byte> bytes)
        {
            bytes.Add(1); // Start
            bytes.Add(2); // Count
            bytes.AddRange(BitConverter.GetBytes(3u)); // CooldownCount
            bytes.AddRange(new byte[] { 10, 20, 30 }); // Cooldowns
            return bytes;
        }

        [Test]
        public void TestSpellDelayed()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleSpellDelayed", Opcode.SMSG_SPELL_DELAYED), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Caster PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(250)); // ActualDelay
            AssertParsed(0x660030, bytes.ToArray(), V550SpellHandler.HandleSpellDelayed);
        }

        [Test]
        public void TestSpellFailure()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleSpellFailure", Opcode.SMSG_SPELL_FAILURE), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterUnit
            bytes.AddRange(new byte[2]); // CastID
            bytes.AddRange(BitConverter.GetBytes(1234)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(5678)); // SpellXSpellVisual
            bytes.AddRange(BitConverter.GetBytes((short)0)); // Reason
            AssertParsed(0x660044, bytes.ToArray(), V550SpellHandler.HandleSpellFailure);
        }

        [Test]
        public void TestSpellFailedOther()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleSpellFailedOther", Opcode.SMSG_SPELL_FAILED_OTHER), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterUnit
            bytes.AddRange(new byte[2]); // CastID
            bytes.AddRange(BitConverter.GetBytes(1234u)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(5678)); // SpellXSpellVisual
            bytes.Add(3); // Reason
            AssertParsed(0x660046, bytes.ToArray(), V550SpellHandler.HandleSpellFailedOther);
        }

        [Test]
        public void TestPetCastFailed()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandlePetCastFailed", Opcode.SMSG_PET_CAST_FAILED), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CastID
            bytes.AddRange(BitConverter.GetBytes(1234)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(0)); // Reason
            bytes.AddRange(BitConverter.GetBytes(111)); // FailedArg1
            bytes.AddRange(BitConverter.GetBytes(222)); // FailedArg2
            AssertParsed(0x660049, bytes.ToArray(), V550SpellHandler.HandlePetCastFailed);
        }

        [Test]
        public void TestResyncRunes()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleResyncRunes", Opcode.SMSG_RESYNC_RUNES), Is.True);
            var bytes = RuneData(new List<byte>());
            AssertParsed(0x660050, bytes.ToArray(), V550SpellHandler.HandleResyncRunes);
        }

        [Test]
        public void TestConvertRune()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleConvertRune", Opcode.SMSG_CONVERT_RUNE), Is.True);
            var bytes = RuneData(new List<byte>());
            bytes.AddRange(BitConverter.GetBytes(4u)); // Index
            bytes.AddRange(BitConverter.GetBytes(5u)); // Rune
            AssertParsed(0x660051, bytes.ToArray(), V550SpellHandler.HandleConvertRune);
        }
    }
}
