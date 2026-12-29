using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V251PetHandler = WowPacketParserModule.V2_5_1_38835.Parsers.PetHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V251254PetNameInvalidValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V2_5_1_38644, 0x26BE);
            yield return new TestCaseData(ClientVersionBuild.V2_5_1_39640, 0x26BE);
            yield return new TestCaseData(ClientVersionBuild.V2_5_2_39926, 0x26BA);
            yield return new TestCaseData(ClientVersionBuild.V2_5_2_41510, 0x26BA);
            yield return new TestCaseData(ClientVersionBuild.V2_5_3_41812, 0x26BC);
            yield return new TestCaseData(ClientVersionBuild.V2_5_3_42598, 0x26BC);
            yield return new TestCaseData(ClientVersionBuild.V2_5_4_42800, 0x26BE);
            yield return new TestCaseData(ClientVersionBuild.V2_5_4_44833, 0x26BE);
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
            Assert.That(HasRegisteredParser(typeof(V251PetHandler), "HandlePetNameInvalid",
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
            V251PetHandler.HandlePetNameInvalid(packet);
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
            V251PetHandler.HandlePetNameInvalid(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Pup"));
        }
    }
}
