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
    public class V550554PetSpellsMessageSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63311);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        private static byte[] BuildPacket()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes((short)0)); // CreatureFamily
            bytes.AddRange(BitConverter.GetBytes((short)0)); // Specialization
            bytes.AddRange(BitConverter.GetBytes(0)); // TimeLimit
            bytes.AddRange(new byte[3]); // CommandState, Flag, ReactState

            for (var i = 0; i < 10; ++i)
                bytes.AddRange(BitConverter.GetBytes(0u)); // ActionButtons

            bytes.AddRange(BitConverter.GetBytes(1)); // ActionsCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // CooldownsCount
            bytes.AddRange(BitConverter.GetBytes(1u)); // SpellHistoryCount

            bytes.AddRange(BitConverter.GetBytes(0u)); // one action

            bytes.AddRange(BitConverter.GetBytes(42)); // SpellID
            bytes.AddRange(BitConverter.GetBytes(1000)); // Duration
            bytes.AddRange(BitConverter.GetBytes(2000)); // CategoryDuration
            bytes.AddRange(BitConverter.GetBytes(1.5f)); // ModRate
            bytes.AddRange(BitConverter.GetBytes((short)3)); // Category

            bytes.AddRange(BitConverter.GetBytes(7)); // CategoryID
            bytes.AddRange(BitConverter.GetBytes(500)); // RecoveryTime
            bytes.AddRange(BitConverter.GetBytes(0.75f)); // ChargeModRate
            bytes.Add(0); // ConsumedCharges

            return bytes.ToArray();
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
        public void TestPetSpellsMessageRegistration(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandlePetSpells",
                Opcode.SMSG_PET_SPELLS_MESSAGE), Is.True);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetSpellsMessage(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildPacket();
            var packet = new Packet(bytes, 0x660014, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V550SpellHandler.HandlePetSpells(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
