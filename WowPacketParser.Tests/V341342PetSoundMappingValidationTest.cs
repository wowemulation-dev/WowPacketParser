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
    public class V341342PetSoundMappingValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_1_47612);
            yield return new TestCaseData(ClientVersionBuild.V3_4_1_49936);
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50063);
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50664);
        }

        private static IEnumerable<TestCaseData> DismissRawBuilds()
        {
            yield return new TestCaseData(ClientVersionBuild.V3_4_0_45327);
            yield return new TestCaseData(ClientVersionBuild.V3_4_0_47168);
            yield return new TestCaseData(ClientVersionBuild.V3_4_1_47612);
            yield return new TestCaseData(ClientVersionBuild.V3_4_1_49936);
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50063);
            yield return new TestCaseData(ClientVersionBuild.V3_4_2_50664);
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
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // UnitGUID
            bytes.AddRange(BitConverter.GetBytes(7)); // Action
            var packet = new Packet(bytes.ToArray(), 0x26A2, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V340PetHandler.HandlePetSound(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Count));
        }

        [TestCaseSource(nameof(DismissRawBuilds))]
        public void TestPetDismissSoundRawWrapper(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetDismissSoundRaw",
                Opcode.SMSG_PET_DISMISS_SOUND), Is.True);
            Assert.That(HasRegisteredParser(typeof(V340PetHandler), "HandlePetDismissSound",
                Opcode.SMSG_PET_DISMISS_SOUND), Is.False);
            var bytes = new byte[] { 0xDE, 0xAD, 0xBE, 0xEF, 0x01, 0x02, 0x03 };
            var packet = new Packet(bytes, 0x269E, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");
            V340PetHandler.HandlePetDismissSoundRaw(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
