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
    public class V550GuildEventValidationTest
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
        public void TestGuildInvite(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[43], 0x520012, V550GuildHandler.HandleGuildInvite);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventPlayerLeftNotRemoved(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[7], 0x520033, V550GuildHandler.HandleGuildEventPlayerLeft);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventPlayerLeftRemoved(ClientVersionBuild build)
        {
            var bytes = new byte[14];
            bytes[0] = 0x80; // Removed bit set, zero name lengths
            AssertParsed(build, bytes, 0x520033, V550GuildHandler.HandleGuildEventPlayerLeft);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventNewLeader(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[14], 0x520034, V550GuildHandler.HandleGuildEventNewLeader);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventTabModified(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[6], 0x52003D, V550GuildHandler.HandleGuildEventTabModified);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPetitionRenameGuildResponse(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[3], 0x520042, V550GuildHandler.HandlePetitionRenameGuildResponse);
        }
    }
}
