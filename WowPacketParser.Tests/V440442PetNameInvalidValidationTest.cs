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
    public class V440442PetNameInvalidValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_54481, 0x26C8);
            yield return new TestCaseData(ClientVersionBuild.V4_4_0_57244, 0x26C8);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_57294, 0x26CB);
            yield return new TestCaseData(ClientVersionBuild.V4_4_1_59069, 0x26CB);
            yield return new TestCaseData(ClientVersionBuild.V4_4_2_59185, 0x3B0160);
            yield return new TestCaseData(ClientVersionBuild.V4_4_2_60895, 0x3B0160);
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
            Assert.That(HasRegisteredParser(typeof(V440PetHandler), "HandlePetNameInvalid",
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
            V440PetHandler.HandlePetNameInvalid(packet);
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
            V440PetHandler.HandlePetNameInvalid(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Pup"));
        }
    }
}
