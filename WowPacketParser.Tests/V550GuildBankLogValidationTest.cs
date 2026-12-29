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
    public class V550GuildBankLogValidationTest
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
        public void TestGuildBankQueryResultsEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[25], 0x520026, V550GuildHandler.HandleGuildBankQueryResults);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildBankQueryResultsOneTab(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[8]); // Money
            bytes.AddRange(new byte[4]); // Tab
            bytes.AddRange(new byte[4]); // WithdrawalsRemaining
            bytes.AddRange(BitConverter.GetBytes(1)); // TabInfoCount
            bytes.AddRange(BitConverter.GetBytes(0)); // ItemInfoCount
            bytes.Add(0x80); // FullUpdate bit
            bytes.AddRange(BitConverter.GetBytes(0)); // TabIndex
            bytes.AddRange(new byte[2]); // 7-bit name length + 9-bit icon length
            AssertParsed(build, bytes.ToArray(), 0x520026, V550GuildHandler.HandleGuildBankQueryResults);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildBankLogQueryResultsEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[9], 0x520027, V550GuildHandler.HandleGuildBankLogQueryResult);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildBankLogQueryResultsOneEntry(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0)); // Tab
            bytes.AddRange(BitConverter.GetBytes(1)); // GuildBankLogEntryCount
            bytes.Add(0); // HasWeeklyBonusMoney bit
            bytes.AddRange(new byte[2]); // PlayerGUID empty PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // TimeOffset
            bytes.Add(0); // EntryType SByte
            bytes.Add(0); // four flag bits
            AssertParsed(build, bytes.ToArray(), 0x520027, V550GuildHandler.HandleGuildBankLogQueryResult);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventLogQueryResultsEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[4], 0x52002A, V550GuildHandler.HandleGuildEventLogQueryResults);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildEventLogQueryResultsOneEntry(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // EventEntryCount
            bytes.AddRange(new byte[2]); // PlayerGUID
            bytes.AddRange(new byte[2]); // OtherGUID
            bytes.Add(0); // TransactionType
            bytes.Add(0); // RankID
            bytes.AddRange(BitConverter.GetBytes(0u)); // TransactionDate
            AssertParsed(build, bytes.ToArray(), 0x52002A, V550GuildHandler.HandleGuildEventLogQueryResults);
        }
    }
}
