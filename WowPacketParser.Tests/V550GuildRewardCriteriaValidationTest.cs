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
    public class V550GuildRewardCriteriaValidationTest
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
        public void TestGuildRewardListOneItem(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Version
            bytes.AddRange(BitConverter.GetBytes(1u)); // RewardItemsCount
            bytes.AddRange(BitConverter.GetBytes(0u)); // ItemID
            bytes.AddRange(BitConverter.GetBytes(0u)); // AchievementLogic
            bytes.AddRange(BitConverter.GetBytes(0u)); // AchievementsRequiredCount
            bytes.AddRange(BitConverter.GetBytes(0UL)); // RaceMask
            bytes.AddRange(BitConverter.GetBytes(0)); // MinGuildLevel
            bytes.AddRange(BitConverter.GetBytes(0)); // MinGuildRep
            bytes.AddRange(BitConverter.GetBytes(0L)); // Cost
            AssertParsed(build, bytes.ToArray(), 0x520008, V550GuildHandler.HandleGuildRewardList);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestGuildCriteriaUpdateOneEntry(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // ProgressCount
            bytes.AddRange(BitConverter.GetBytes(0)); // CriteriaID
            bytes.AddRange(BitConverter.GetBytes(0L)); // DateCreated
            bytes.AddRange(BitConverter.GetBytes(0L)); // DateStarted
            bytes.AddRange(BitConverter.GetBytes(0L)); // DateUpdated
            bytes.AddRange(BitConverter.GetBytes(0UL)); // Quantity
            bytes.AddRange(new byte[2]); // PlayerGUID
            bytes.AddRange(BitConverter.GetBytes(0)); // Unused
            bytes.AddRange(BitConverter.GetBytes(0)); // Flags
            AssertParsed(build, bytes.ToArray(), 0x52000B, V550GuildHandler.HandleGuildCriteriaUpdate);
        }
    }
}
