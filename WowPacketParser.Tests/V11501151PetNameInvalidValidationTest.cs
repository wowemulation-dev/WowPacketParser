using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V340PetHandler = WowPacketParserModule.V3_4_0_45166.Parsers.PetHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V11501151PetNameInvalidValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V1_15_0_52146);
            yield return new TestCaseData(ClientVersionBuild.V1_15_0_52610);
            yield return new TestCaseData(ClientVersionBuild.V1_15_1_53181);
            yield return new TestCaseData(ClientVersionBuild.V1_15_1_53623);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_54029);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_54067);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_54092);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_54262);
            yield return new TestCaseData(ClientVersionBuild.V1_15_2_55140);
        }

        private static int PetNameInvalidOpcode(ClientVersionBuild build)
        {
            return build >= ClientVersionBuild.V1_15_2_54029 && build < ClientVersionBuild.V1_15_3_55515
                ? 0x26C6
                : 0x26C4;
        }

        private static bool HasRegisteredParser(Type type, string methodName, Opcode opcode)
        {
            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        private static void Run(ClientVersionBuild build, bool declined)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetNameInvalid",
                Opcode.SMSG_PET_NAME_INVALID), Is.True);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.Add(0); // Result
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // PetNumber
            bytes.Add(3); // NewName length bits
            bytes.Add(declined ? (byte)0x81 : (byte)0x00);
            if (declined)
            {
                bytes.Add(0);
                bytes.Add(0);
                bytes.Add(0);
                bytes.Add(0);
                bytes.Add((byte)'A');
            }
            bytes.AddRange(Encoding.UTF8.GetBytes("Pup")); // NewName
            var writer = new StringBuilder();
            var packet = new Packet(bytes.ToArray(), PetNameInvalidOpcode(build), DateTime.UtcNow,
                Direction.ServerToClient, 0, writer, "test");
            V340PetHandler.HandlePetNameInvalid(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
            Assert.That(writer.ToString(), Does.Contain("Pup"));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetNameInvalid(ClientVersionBuild build)
        {
            Run(build, false);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetNameInvalidWithDeclinedNames(ClientVersionBuild build)
        {
            Run(build, true);
        }
    }
}
