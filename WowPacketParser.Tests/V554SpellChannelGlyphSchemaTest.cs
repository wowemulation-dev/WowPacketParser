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
    public class V554SpellChannelGlyphSchemaTest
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
        public void TestSpellChannelUpdate()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleSpellChannelUpdate", Opcode.SMSG_SPELL_CHANNEL_UPDATE), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterGUID PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(500)); // TimeRemaining
            AssertParsed(0x660024, bytes.ToArray(), V550SpellHandler.HandleSpellChannelUpdate);
        }

        [Test]
        public void TestSpellPrepare()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("SpellPrepare", Opcode.SMSG_SPELL_PREPARE), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // ClientCastID PackedGuid128 zero mask
            bytes.AddRange(new byte[2]); // ServerCastID PackedGuid128 zero mask
            AssertParsed(0x660029, bytes.ToArray(), V550SpellHandler.SpellPrepare);
        }

        [Test]
        public void TestSupercededSpells()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleSupercededSpells", Opcode.SMSG_SUPERCEDED_SPELLS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // spellCount

            bytes.AddRange(BitConverter.GetBytes(100)); // SpellID
            bytes.Add(0xF0); // IsFavorite, hasEquipable, hasSuperceded, hasTraitDefinition
            bytes.AddRange(BitConverter.GetBytes(4)); // EquipableSpellInvSlot
            bytes.AddRange(BitConverter.GetBytes(200)); // Superceded
            bytes.AddRange(BitConverter.GetBytes(300)); // TraitDefinitionID

            bytes.AddRange(BitConverter.GetBytes(101)); // SpellID
            bytes.Add(0x80); // IsFavorite only

            AssertParsed(0x66003D, bytes.ToArray(), V550SpellHandler.HandleSupercededSpells);
        }

        [Test]
        public void TestActiveGlyphs()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleActiveGlyphs", Opcode.SMSG_ACTIVE_GLYPHS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // GlyphsCount
            bytes.AddRange(BitConverter.GetBytes(100u)); // SpellID
            bytes.AddRange(BitConverter.GetBytes((ushort)1)); // GlyphID
            bytes.AddRange(BitConverter.GetBytes(101u)); // SpellID
            bytes.AddRange(BitConverter.GetBytes((ushort)2)); // GlyphID
            bytes.Add(0x80); // IsFullUpdate bit7
            AssertParsed(0x660045, bytes.ToArray(), V550SpellHandler.HandleActiveGlyphs);
        }
    }
}
