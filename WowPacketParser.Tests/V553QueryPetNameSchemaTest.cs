using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550QueryHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553QueryPetNameSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_64802);
            yield return new TestCaseData(ClientVersionBuild.V5_5_3_67509);
        }

        private static void AssertParsed(ClientVersionBuild build, int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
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

        [TestCaseSource(nameof(Builds))]
        public void TestPetNameResponseNoData(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550QueryHandler), "HandlePetNameQueryResponse",
                Opcode.SMSG_QUERY_PET_NAME_RESPONSE), Is.True);

            AssertParsed(build, 0x3E000B, new byte[] { 0, 0, 0 }, V550QueryHandler.HandlePetNameQueryResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetNameResponseWithData(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PetID PackedGuid128 zero mask
            bytes.Add(0x80); // HasData = true, all lengths zero
            bytes.AddRange(new byte[5]); // remaining bitfields
            bytes.AddRange(new byte[8]); // Timestamp
            AssertParsed(build, 0x3E000B, bytes.ToArray(), V550QueryHandler.HandlePetNameQueryResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlePetNameResponseNoData(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550QueryHandler), "HandleBattlePetQueryResponse",
                Opcode.SMSG_QUERY_BATTLE_PET_NAME_RESPONSE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // BattlePetID PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(42)); // CreatureID
            bytes.AddRange(new byte[8]); // Timestamp
            bytes.Add(0); // Allow = false
            AssertParsed(build, 0x3E000C, bytes.ToArray(), V550QueryHandler.HandleBattlePetQueryResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlePetNameResponseWithData(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // BattlePetID PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(42)); // CreatureID
            bytes.AddRange(new byte[8]); // Timestamp
            bytes.Add(0x80); // Allow = true, all lengths zero
            bytes.AddRange(new byte[5]); // remaining bitfields
            AssertParsed(build, 0x3E000C, bytes.ToArray(), V550QueryHandler.HandleBattlePetQueryResponse);
        }
    }
}
