using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550GuildHandler = WowPacketParserModule.V5_5_0_61735.Parsers.GuildHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550GuildChannelExtendedValidationTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static Packet NewPacket(byte[] bytes, int opcode)
        {
            return new Packet(bytes, opcode, DateTime.UtcNow, Direction.ServerToClient, 0, new StringBuilder(), "test");
        }

        private static void AssertParsed(ClientVersionBuild build, byte[] bytes, int opcode, Action<Packet> handler)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var packet = NewPacket(bytes, opcode);
            handler(packet);
            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static IEnumerable<TestCaseData> Builds()
        {
            yield return new TestCaseData(ClientVersionBuild.V5_5_0_61735);
            yield return new TestCaseData(ClientVersionBuild.V1_15_9_69722);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_65417);
            yield return new TestCaseData(ClientVersionBuild.V2_5_5_68101);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_68502);
            yield return new TestCaseData(ClientVersionBuild.V2_5_6_70006);
            yield return new TestCaseData(ClientVersionBuild.V5_5_4_70032);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildCriteriaDeleted(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0, 0, 0, 0 }, 0x52000E, V550GuildHandler.HandleGuildCriteriaDeleted);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildPartyState(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[13], 0x520013, V550GuildHandler.HandleGuildPartyState);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildChallengeUpdate(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[96], 0x52001A, V550GuildHandler.HandleGuildChallengeUpdate);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildFlaggedForRename(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0x80 }, 0x520024, V550GuildHandler.HandleGuildFlaggedForRename);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildPermissionsQueryResult(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[20], 0x520029, V550GuildHandler.HandleGuildPermissionsQueryResult);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventPlayerJoined(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[7], 0x520032, V550GuildHandler.HandleGuildEventPlayerJoined);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventPresenceChange(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[7], 0x520037, V550GuildHandler.HandleGuildEventPresenceChange);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventStatusChange(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0, 0, 0x80 }, 0x520038, V550GuildHandler.HandleGuildEventStatusChange);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventRankChanged(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x52003A, V550GuildHandler.HandleGuildEventRankChanged);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventTabTextChanged(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x52003E, V550GuildHandler.HandleGuildEventTabTextChanged);
        }
    }
}
