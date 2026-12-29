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
    public class V550GuildZeroAndRosterHeaderValidationTest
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
        public void TestGuildMemberDailyReset(ClientVersionBuild build)
        {
            AssertParsed(build, Array.Empty<byte>(), 0x52002C, V550GuildHandler.HandleGuildZero);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventDisbanded(ClientVersionBuild build)
        {
            AssertParsed(build, Array.Empty<byte>(), 0x520035, V550GuildHandler.HandleGuildZero);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventRanksUpdated(ClientVersionBuild build)
        {
            AssertParsed(build, Array.Empty<byte>(), 0x520039, V550GuildHandler.HandleGuildZero);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventTabAdded(ClientVersionBuild build)
        {
            AssertParsed(build, Array.Empty<byte>(), 0x52003B, V550GuildHandler.HandleGuildZero);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventBankContentsChanged(ClientVersionBuild build)
        {
            AssertParsed(build, Array.Empty<byte>(), 0x520040, V550GuildHandler.HandleGuildZero);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildRosterOuterHeaderEmptyMembers(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // NumAccounts
            bytes.AddRange(BitConverter.GetBytes(0u)); // CreateDate
            bytes.AddRange(BitConverter.GetBytes(0u)); // GuildFlags
            bytes.AddRange(BitConverter.GetBytes(0u)); // MemberDataCount
            bytes.AddRange(new byte[3]); // 11-bit welcome length + 11-bit info length
            AssertParsed(build, bytes.ToArray(), 0x520003, V550GuildHandler.HandleGuildRoster);
        }
    }
}
