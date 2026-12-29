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
using V550MiscHandler = WowPacketParserModule.V5_5_0_61735.Parsers.MiscellaneousHandler;
using V550SpellHandler = WowPacketParserModule.V5_5_0_61735.Parsers.SpellHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553PlayerGuildEventSchemaTest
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
        public void TestPlayerBound(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550SpellHandler), "HandlePlayerBound",
                Opcode.SMSG_PLAYER_BOUND), Is.True);

            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(1234u)); // AreaID
            AssertParsed(build, 0x4E0000, bytes.ToArray(), V550SpellHandler.HandlePlayerBound);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPlayerSkinned(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550MiscHandler), "HandlePlayerSkinned",
                Opcode.SMSG_PLAYER_SKINNED), Is.True);

            AssertParsed(build, 0x4E000E, new byte[] { 0x80 }, V550MiscHandler.HandlePlayerSkinned);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventPlayerJoined(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GuildHandler), "HandleGuildEventPlayerJoined",
                Opcode.SMSG_GUILD_EVENT_PLAYER_JOINED), Is.True);

            AssertParsed(build, 0x460032, new byte[7], V550GuildHandler.HandleGuildEventPlayerJoined);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventPlayerLeftNotRemoved(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GuildHandler), "HandleGuildEventPlayerLeft",
                Opcode.SMSG_GUILD_EVENT_PLAYER_LEFT), Is.True);

            AssertParsed(build, 0x460033, new byte[7], V550GuildHandler.HandleGuildEventPlayerLeft);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventPlayerLeftRemoved(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GuildHandler), "HandleGuildEventPlayerLeft",
                Opcode.SMSG_GUILD_EVENT_PLAYER_LEFT), Is.True);

            var bytes = new byte[14];
            bytes[0] = 0x80; // Removed bit set, zero name lengths
            AssertParsed(build, 0x460033, bytes, V550GuildHandler.HandleGuildEventPlayerLeft);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventNewLeader(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GuildHandler), "HandleGuildEventNewLeader",
                Opcode.SMSG_GUILD_EVENT_NEW_LEADER), Is.True);

            AssertParsed(build, 0x460034, new byte[14], V550GuildHandler.HandleGuildEventNewLeader);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventMotd(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser(typeof(V550GuildHandler), "HandleGuildEventMotd",
                Opcode.SMSG_GUILD_EVENT_MOTD), Is.True);

            AssertParsed(build, 0x460036, new byte[2], V550GuildHandler.HandleGuildEventMotd);
        }
    }
}
