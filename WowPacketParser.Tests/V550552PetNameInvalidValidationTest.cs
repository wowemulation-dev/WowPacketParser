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

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550552PetNameInvalidValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735, 0x3C0163);
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_62959, 0x3C0163);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63311, 0x3A0166);
            yield return new TestCaseData(ClientVersionBuild.V5_5_1_63698, 0x3A0166);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64068, 0x3A0167);
            yield return new TestCaseData(ClientVersionBuild.V5_5_2_64481, 0x3A0167);
        }

        private static IEnumerable<TestCaseData> UInt32ResultBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802, 0x3A0167);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_67509, 0x3A0167);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032, 0x460172);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_63829, 0x3A0166);
            yield return new TestCaseData(ClientVersionBuild.V1_15_8_66564, 0x3A0167);
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722, 0x460172);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502, 0x460172);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006, 0x460172);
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
        public void TestPetNameInvalid(ClientVersionBuild build, int opcode)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetNameInvalid",
                Opcode.SMSG_PET_NAME_INVALID), Is.True);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.Add(0); // Result
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // PetNumber
            bytes.Add(3); // NewName length bits
            bytes.Add(0); // HasDeclinedNames bit7 clear
            bytes.AddRange(Encoding.UTF8.GetBytes("Pup")); // NewName
            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");
            V550PetHandler.HandlePetNameInvalid(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Pup"));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetNameInvalidWithDeclinedNames(ClientVersionBuild build, int opcode)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.Add(0); // Result
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // PetNumber
            bytes.Add(3); // NewName length bits
            bytes.Add(0x81); // HasDeclinedNames bit7 set, first declined length = 1
            bytes.Add(0);
            bytes.Add(0);
            bytes.Add(0);
            bytes.Add(0);
            bytes.Add((byte)'A'); // first declined name
            bytes.AddRange(Encoding.UTF8.GetBytes("Pup")); // NewName
            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");
            V550PetHandler.HandlePetNameInvalid(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Pup"));
        }

        [TestCaseSource(nameof(UInt32ResultBuilds))]
        public void TestPetNameInvalidUInt32Result(ClientVersionBuild build, int opcode)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550PetHandler), "HandlePetNameInvalid",
                Opcode.SMSG_PET_NAME_INVALID), Is.True);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // Result
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // PetNumber
            bytes.Add(3); // NewName length bits
            bytes.Add(0); // HasDeclinedNames bit7 clear
            bytes.AddRange(Encoding.UTF8.GetBytes("Pup")); // NewName
            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");
            V550PetHandler.HandlePetNameInvalid(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Pup"));
        }

        [TestCaseSource(nameof(UInt32ResultBuilds))]
        public void TestPetNameInvalidWithDeclinedNamesUInt32Result(ClientVersionBuild build, int opcode)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // Result
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // PetNumber
            bytes.Add(3); // NewName length bits
            bytes.Add(0x81); // HasDeclinedNames bit7 set, first declined length = 1
            bytes.Add(0);
            bytes.Add(0);
            bytes.Add(0);
            bytes.Add(0);
            bytes.Add((byte)'A'); // first declined name
            bytes.AddRange(Encoding.UTF8.GetBytes("Pup")); // NewName
            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), opcode, DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");
            V550PetHandler.HandlePetNameInvalid(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Pup"));
        }
    }
}
