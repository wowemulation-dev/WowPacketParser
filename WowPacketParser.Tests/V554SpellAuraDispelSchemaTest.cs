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
    public class V554SpellAuraDispelSchemaTest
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
        public void TestSpellCategoryCooldown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleSpellCategoryCooldown",
                Opcode.SMSG_SPELL_CATEGORY_COOLDOWN), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // Category
            bytes.AddRange(BitConverter.GetBytes(2)); // Unk1
            bytes.AddRange(BitConverter.GetBytes(1.5f)); // Unk2
            bytes.Add(0x80); // Unk3 bit7
            AssertParsed(0x660006, bytes.ToArray(), V550SpellHandler.HandleSpellCategoryCooldown);
        }

        [Test]
        public void TestAuraPointsDepleted()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleAuraPointsDepleted",
                Opcode.SMSG_AURA_POINTS_DEPLETED), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // Unit PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes((ushort)3)); // Slot
            bytes.Add(4); // EffectIndex
            AssertParsed(0x660012, bytes.ToArray(), V550SpellHandler.HandleAuraPointsDepleted);
        }

        [Test]
        public void TestDispelFailed()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleDispelFailed",
                Opcode.SMSG_DISPEL_FAILED), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // CasterGUID
            bytes.AddRange(new byte[2]); // VictimGUID
            bytes.AddRange(BitConverter.GetBytes(1234u)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(2u)); // failedSpellsCount
            bytes.AddRange(BitConverter.GetBytes(200u)); // FailedSpellID
            bytes.AddRange(BitConverter.GetBytes(201u)); // FailedSpellID
            AssertParsed(0x66001F, bytes.ToArray(), V550SpellHandler.HandleDispelFailed);
        }

        [Test]
        public void TestSpellDispelLogThirdBit()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleSpellDispelLog",
                Opcode.SMSG_SPELL_DISPELL_LOG), Is.True);
            var bytes = new List<byte>();
            bytes.Add(0x20); // IsSteal bit7=false, IsBreak bit6=false, third bit5=true
            bytes.AddRange(new byte[2]); // TargetGUID
            bytes.AddRange(new byte[2]); // CasterGUID
            bytes.AddRange(BitConverter.GetBytes(1234u)); // DispelledBySpellID
            bytes.AddRange(BitConverter.GetBytes(0u)); // DispelCount
            ClientLocale.SetLocale("enUS");
            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), 0x660007, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");
            V550SpellHandler.HandleSpellDispelLog(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("UnkBit: True"));
            Assert.That(writer.ToString(), Does.Contain("IsSteal: False"));
            Assert.That(writer.ToString(), Does.Contain("IsBreak: False"));
        }
    }
}
