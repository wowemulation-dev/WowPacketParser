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
    public class V344345PetModeValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_59817);
            yield return new TestCaseData(ClientVersionBuild.V3_4_4_61581);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_61815);
            yield return new TestCaseData(ClientVersionBuild.V3_4_5_63697);
        }

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = new Packet(bytes, 0x3C001F, DateTime.UtcNow,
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

        [TestCaseSource(nameof(Builds))]
        public void TestPetMode(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetMode",
                Opcode.SMSG_PET_MODE), Is.True);
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetGUID
            bytes.Add(6); // CommandState
            bytes.Add(1); // Flag
            bytes.Add(2); // ReactState
            AssertParsed(build, bytes.ToArray(), V340PetHandler.HandlePetMode);
        }
    }
}
