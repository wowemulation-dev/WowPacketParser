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
using V550LfgHandler = WowPacketParserModule.V5_5_0_61735.Parsers.LfgHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553GuildEventLfgListSchemaTest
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
        public void TestGuildEventPresenceChange(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GuildHandler), "HandleGuildEventPresenceChange",
                Opcode.SMSG_GUILD_EVENT_PRESENCE_CHANGE), Is.True);

            AssertParsed(build, 0x460037, new byte[7], V550GuildHandler.HandleGuildEventPresenceChange);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventStatusChange(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GuildHandler), "HandleGuildEventStatusChange",
                Opcode.SMSG_GUILD_EVENT_STATUS_CHANGE), Is.True);

            AssertParsed(build, 0x460038, new byte[] { 0, 0, 0x80 }, V550GuildHandler.HandleGuildEventStatusChange);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestLfgListUpdateBlacklist(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550LfgHandler), "HandleLFGListUpdateBlacklist",
                Opcode.SMSG_LFG_LIST_UPDATE_BLACKLIST), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(2)); // BlacklistEntryCount
            for (int i = 0; i < 2; i++)
            {
                bytes.AddRange(BitConverter.GetBytes(100 + i)); // ActivityID
                bytes.AddRange(BitConverter.GetBytes(200 + i)); // Reason
            }
            AssertParsed(build, 0x48000E, bytes.ToArray(), V550LfgHandler.HandleLFGListUpdateBlacklist);
        }
    }
}
