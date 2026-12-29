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
using V550CombatLogHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CombatLogHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V554SpellHistoryModifierSchemaTest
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

        private static bool HasRegisteredParser(Type type, string methodName, Opcode opcode)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [Test]
        public void TestSendKnownSpells()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandleSendKnownSpells",
                Opcode.SMSG_SEND_KNOWN_SPELLS), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x80); // InitialLogin bit7
            bytes.AddRange(BitConverter.GetBytes(2u)); // KnownSpellsCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // FavoriteSpellsCount
            bytes.AddRange(BitConverter.GetBytes(100u)); // KnownSpellId
            bytes.AddRange(BitConverter.GetBytes(101u)); // KnownSpellId
            bytes.AddRange(BitConverter.GetBytes(200u)); // FavoriteSpellId
            AssertParsed(0x660019, bytes.ToArray(), V550SpellHandler.HandleSendKnownSpells);
        }

        private static byte[] SpellHistory()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2)); // SpellHistoryEntryCount

            bytes.AddRange(BitConverter.GetBytes(100u)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(1u)); // ItemID
            bytes.AddRange(BitConverter.GetBytes(2u)); // Category
            bytes.AddRange(BitConverter.GetBytes(30)); // RecoveryTime
            bytes.AddRange(BitConverter.GetBytes(60)); // CategoryRecoveryTime
            bytes.AddRange(BitConverter.GetBytes(1.25f)); // ModRate
            bytes.Add(0xE0); // unused622_1 bit7, unused622_2 bit6, OnHold bit5
            bytes.AddRange(BitConverter.GetBytes(10u)); // Unk_622_1
            bytes.AddRange(BitConverter.GetBytes(20u)); // Unk_622_2

            bytes.AddRange(BitConverter.GetBytes(101u)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(3u)); // ItemID
            bytes.AddRange(BitConverter.GetBytes(4u)); // Category
            bytes.AddRange(BitConverter.GetBytes(0)); // RecoveryTime
            bytes.AddRange(BitConverter.GetBytes(0)); // CategoryRecoveryTime
            bytes.AddRange(BitConverter.GetBytes(1.0f)); // ModRate
            bytes.Add(0x20); // OnHold only
            return bytes.ToArray();
        }

        [Test]
        public void TestSendSpellHistory()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandleSendSpellHistory",
                Opcode.SMSG_SEND_SPELL_HISTORY), Is.True);
            AssertParsed(0x66001A, SpellHistory(), V550SpellHandler.HandleSendSpellHistory);
        }

        [Test]
        public void TestRefreshSpellHistory()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandleSendSpellHistory",
                Opcode.SMSG_REFRESH_SPELL_HISTORY), Is.True);
            AssertParsed(0x66001B, SpellHistory(), V550SpellHandler.HandleSendSpellHistory);
        }

        [Test]
        public void TestSendUnlearnSpells()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandleSendUnlearnSpells",
                Opcode.SMSG_SEND_UNLEARN_SPELLS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // UnlearnSpellsCount
            bytes.AddRange(BitConverter.GetBytes(100u)); // KnownSpellId
            bytes.AddRange(BitConverter.GetBytes(101u)); // KnownSpellId
            AssertParsed(0x66001D, bytes.ToArray(), V550SpellHandler.HandleSendUnlearnSpells);
        }

        private static byte[] SpellModifiers()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // SpellModifierCount

            bytes.Add(1); // SpellMod
            bytes.AddRange(BitConverter.GetBytes(2u)); // SpellModifierDataCount
            bytes.AddRange(BitConverter.GetBytes(1.5f)); // ModifierValue
            bytes.Add(2); // ClassIndex
            bytes.AddRange(BitConverter.GetBytes(2.5f)); // ModifierValue
            bytes.Add(3); // ClassIndex

            bytes.Add(2); // SpellMod
            bytes.AddRange(BitConverter.GetBytes(1u)); // SpellModifierDataCount
            bytes.AddRange(BitConverter.GetBytes(3.5f)); // ModifierValue
            bytes.Add(4); // ClassIndex
            return bytes.ToArray();
        }

        [Test]
        public void TestSetSpellModifierFlat()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550CombatLogHandler), "HandleSetSpellModifierFlat",
                Opcode.SMSG_SET_FLAT_SPELL_MODIFIER), Is.True);
            AssertParsed(0x660025, SpellModifiers(), V550CombatLogHandler.HandleSetSpellModifierFlat);
        }

        [Test]
        public void TestSetSpellModifierPct()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser(typeof(V550CombatLogHandler), "HandleSetSpellModifierFlat",
                Opcode.SMSG_SET_PCT_SPELL_MODIFIER), Is.True);
            AssertParsed(0x660026, SpellModifiers(), V550CombatLogHandler.HandleSetSpellModifierFlat);
        }
    }
}
