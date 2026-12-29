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

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V440442PetValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_54481);
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_57244);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_57294);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_59069);
            yield return new TestCaseData(ClientVersionBuild.V4_4_2_59185);
            yield return new TestCaseData(ClientVersionBuild.V4_4_2_60895);
        }

        private static int OpcodeFor(ClientVersionBuild build, int oldOpcode, int v441Opcode, int v442Opcode)
        {
            if (build >= ClientVersionBuild.V4_4_2_59185)
                return v442Opcode;
            if (build >= ClientVersionBuild.V4_4_1_57294)
                return v441Opcode;
            return oldOpcode;
        }

        private static Packet NewPacket(ClientVersionBuild build, int opcode, byte[] bytes)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            return new Packet(bytes, opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static void AssertParsed(ClientVersionBuild build, int opcode, byte[] bytes, Action<Packet> handler)
        {
            var packet = NewPacket(build, opcode, bytes);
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
            Assert.That(HasRegisteredParser(typeof(V440PetHandler), "HandlePetSound",
                Opcode.SMSG_PET_ACTION_SOUND), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // Action
            AssertParsed(build, OpcodeFor(build, 0x26A4, 0x26A7, 0x3B013C), bytes.ToArray(), V440PetHandler.HandlePetSound);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetLearnedSpells(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser(typeof(V440PetHandler), "HandlePetSpellsLearnedRemoved",
                Opcode.SMSG_PET_LEARNED_SPELLS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2u)); // Count
            bytes.AddRange(BitConverter.GetBytes(11)); // SpellID 1
            bytes.AddRange(BitConverter.GetBytes(22)); // SpellID 2
            AssertParsed(build, OpcodeFor(build, 0x2C4E, 0x2C4E, 0x51003E), bytes.ToArray(), V440PetHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetUnlearnedSpells(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser(typeof(V440PetHandler), "HandlePetSpellsLearnedRemoved",
                Opcode.SMSG_PET_UNLEARNED_SPELLS), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.AddRange(BitConverter.GetBytes(33)); // SpellID 1
            AssertParsed(build, OpcodeFor(build, 0x2C4F, 0x2C4F, 0x51003F), bytes.ToArray(), V440PetHandler.HandlePetSpellsLearnedRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetMode(ClientVersionBuild build)
        {
            Assert.That(HasRegisteredParser(typeof(V440PetHandler), "HandlePetMode",
                Opcode.SMSG_PET_MODE), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetGUID
            if (build >= ClientVersionBuild.V4_4_2_59185)
            {
                bytes.Add(6); // CommandState
                bytes.Add(1); // Flag
                bytes.Add(2); // ReactState
                var packet = NewPacket(build, OpcodeFor(build, 0x2589, 0x258B, 0x3B001F), bytes.ToArray());
                V440PetHandler.HandlePetMode(packet);
                Assert.That(packet.Position, Is.EqualTo(bytes.Count));
                Assert.That(packet.Writer.ToString(), Does.Contain("Flag: 1"));
            }
            else
            {
                bytes.AddRange(BitConverter.GetBytes((ushort)0x0102)); // PetModeAndOrders
                bytes.Add(3); // ReactState
                AssertParsed(build, OpcodeFor(build, 0x2589, 0x258B, 0x3B001F), bytes.ToArray(), V440PetHandler.HandlePetMode);
            }
        }
    }
}
