using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using V550GuildHandler = WowPacketParserModule.V5_5_0_61735.Parsers.GuildHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553GuildQueryResultSchemaTest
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

        private static bool HasRegisteredParser(string methodName, Opcode opcode)
        {
            var method = typeof(V550GuildHandler).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildBankTextQueryResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandleGuildBankTextQueryResult",
                Opcode.SMSG_GUILD_BANK_TEXT_QUERY_RESULT), Is.True);

            byte[] text = Encoding.ASCII.GetBytes("Gold\0"); // 5 bytes
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(3)); // Tab
            bytes.Add((byte)(text.Length >> 6)); // 14-bit length high bits
            bytes.Add((byte)((text.Length & 0x3F) << 2)); // 14-bit length low bits + 2 pad bits
            bytes.AddRange(text);
            AssertParsed(build, 0x46002B, bytes.ToArray(), V550GuildHandler.HandleGuildBankTextQueryResult);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildCommandResult(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandleGuildCommandResult",
                Opcode.SMSG_GUILD_COMMAND_RESULT), Is.True);

            byte[] name = Encoding.ASCII.GetBytes("Guild"); // 5 bytes
            var bytes = new List<byte>();
            bytes.Add(1); // Result
            bytes.Add(2); // Command
            bytes.Add((byte)name.Length); // Name length
            bytes.AddRange(name);
            AssertParsed(build, 0x460002, bytes.ToArray(), V550GuildHandler.HandleGuildCommandResult);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildCriteriaDeleted(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandleGuildCriteriaDeleted",
                Opcode.SMSG_GUILD_CRITERIA_DELETED), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // GuildGUID PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(42)); // CriteriaID
            AssertParsed(build, 0x46000E, bytes.ToArray(), V550GuildHandler.HandleGuildCriteriaDeleted);
        }
    }
}
