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
    public class V553QueryPetitionItemTextSchemaTest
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
        public void TestQueryPetitionResponseDenied(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550QueryHandler), "HandleQueryPetitionResponse",
                Opcode.SMSG_QUERY_PETITION_RESPONSE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42)); // PetitionID
            bytes.Add(0); // Allow = false
            AssertParsed(build, 0x3E000D, bytes.ToArray(), V550QueryHandler.HandleQueryPetitionResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQueryPetitionResponseAllowed(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42)); // outer PetitionID
            bytes.Add(0x80); // Allow = true
            bytes.AddRange(BitConverter.GetBytes(43)); // inner PetitionID
            bytes.AddRange(new byte[2]); // Petitioner PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(1)); // MinSignatures
            bytes.AddRange(BitConverter.GetBytes(10)); // MaxSignatures
            bytes.AddRange(BitConverter.GetBytes(100)); // DeadLine
            bytes.AddRange(BitConverter.GetBytes(200)); // IssueDate
            bytes.AddRange(BitConverter.GetBytes(3)); // AllowedGuildID
            bytes.AddRange(BitConverter.GetBytes(4)); // AllowedClasses
            bytes.AddRange(BitConverter.GetBytes(5)); // AllowedRaces
            bytes.AddRange(BitConverter.GetBytes((short)6)); // AllowedGender
            bytes.AddRange(BitConverter.GetBytes(7)); // AllowedMinLevel
            bytes.AddRange(BitConverter.GetBytes(60)); // AllowedMaxLevel
            bytes.AddRange(BitConverter.GetBytes(0)); // NumChoices
            bytes.Add(1); // StaticType
            bytes.AddRange(BitConverter.GetBytes(99u)); // Muid
            bytes.AddRange(new byte[12]); // 8-bit title len, 12-bit body len, 10x7-bit choice lengths (all zero)
            AssertParsed(build, 0x3E000D, bytes.ToArray(), V550QueryHandler.HandleQueryPetitionResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQueryItemTextResponse(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550QueryHandler), "HandleQueryItemTextResponse",
                Opcode.SMSG_QUERY_ITEM_TEXT_RESPONSE), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x80); // Valid
            bytes.Add(0x00); // 13-bit TextLength high byte
            bytes.Add(0x08); // 13-bit TextLength low 5 bits = 1
            bytes.Add((byte)'A'); // Text
            bytes.AddRange(new byte[2]); // Id PackedGuid128 zero mask
            AssertParsed(build, 0x3E0010, bytes.ToArray(), V550QueryHandler.HandleQueryItemTextResponse);
        }
    }
}
