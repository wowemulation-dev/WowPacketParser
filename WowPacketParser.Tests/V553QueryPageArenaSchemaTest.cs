using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550BattlegroundHandler = WowPacketParserModule.V5_5_0_61735.Parsers.BattlegroundHandler;
using V550QueryHandler = WowPacketParserModule.V5_5_0_61735.Parsers.QueryHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553QueryPageArenaSchemaTest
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
        public void TestPageTextResponseNoData(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550QueryHandler), "HandlePageTextResponse",
                Opcode.SMSG_QUERY_PAGE_TEXT_RESPONSE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // PageTextID
            bytes.Add(0); // Allow = false
            AssertParsed(build, 0x3E0009, bytes.ToArray(), V550QueryHandler.HandlePageTextResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPageTextResponseOnePage(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // PageTextID
            bytes.Add(0x80); // Allow = true
            bytes.AddRange(BitConverter.GetBytes(1)); // PagesCount
            bytes.AddRange(BitConverter.GetBytes(100u)); // ID
            bytes.AddRange(BitConverter.GetBytes(101u)); // NextPageID
            bytes.AddRange(BitConverter.GetBytes(7)); // PlayerConditionID
            bytes.Add(5); // Flags
            bytes.Add(0); // 12-bit length high byte
            bytes.Add(0x10); // 12-bit length low nibble = 1
            bytes.Add((byte)'A'); // Text
            AssertParsed(build, 0x3E0009, bytes.ToArray(), V550QueryHandler.HandlePageTextResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQueryArenaTeamResponseDenied(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550BattlegroundHandler), "HandleQueryArenaTeamResponse",
                Opcode.SMSG_QUERY_ARENA_TEAM_RESPONSE), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // TeamID
            bytes.Add(0); // Allow = false
            AssertParsed(build, 0x3E0012, bytes.ToArray(), V550BattlegroundHandler.HandleQueryArenaTeamResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestQueryArenaTeamResponseAllowed(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(42u)); // outer TeamID
            bytes.Add(0x80); // Allow = true
            for (uint i = 0; i < 7; i++)
                bytes.AddRange(BitConverter.GetBytes(100u + i)); // inner fields
            bytes.Add(0x02); // 7-bit name length = 1
            bytes.Add((byte)'A'); // Name
            AssertParsed(build, 0x3E0012, bytes.ToArray(), V550BattlegroundHandler.HandleQueryArenaTeamResponse);
        }
    }
}
