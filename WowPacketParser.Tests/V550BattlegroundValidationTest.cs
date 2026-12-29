using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V550BattlegroundHandler = WowPacketParserModule.V5_5_0_61735.Parsers.BattlegroundHandler;
using V550CharacterHandler = WowPacketParserModule.V5_5_0_61735.Parsers.CharacterHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V550BattlegroundValidationTest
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

        private static byte[] HeaderBytes()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // RequesterGuid
            bytes.AddRange(BitConverter.GetBytes(0)); // Id
            bytes.AddRange(BitConverter.GetBytes(0)); // Type
            bytes.AddRange(new byte[8]); // Time
            bytes.Add(0); // Unknown925 bit byte
            bytes.AddRange(BitConverter.GetBytes(0u)); // queueIdCount = 0
            bytes.Add(0); // RangeMin
            bytes.Add(0); // RangeMax
            bytes.Add(0); // TeamSize
            bytes.AddRange(BitConverter.GetBytes(0)); // InstanceID
            bytes.Add(0); // RegisteredMatch + TournamentRules bits
            return bytes.ToArray();
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlefieldStatusNeedConfirmation(ClientVersionBuild build)
        {
            var bytes = new List<byte>(HeaderBytes());
            bytes.AddRange(BitConverter.GetBytes(0)); // Mapid
            bytes.AddRange(BitConverter.GetBytes(0)); // Timeout
            bytes.Add(0); // Role
            AssertParsed(build, bytes.ToArray(), 0x4C0000, V550BattlegroundHandler.HandleBattlefieldStatus_NeedConfirmation);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlefieldStatusActive(ClientVersionBuild build)
        {
            var bytes = new List<byte>(HeaderBytes());
            bytes.AddRange(BitConverter.GetBytes(0)); // Mapid
            bytes.AddRange(BitConverter.GetBytes(0)); // ShutdownTimer
            bytes.AddRange(BitConverter.GetBytes(0)); // StartTimer
            bytes.Add(0); // ArenaFaction
            bytes.Add(0); // LeftEarly + IsInBrawl bits
            AssertParsed(build, bytes.ToArray(), 0x4C0001, V550BattlegroundHandler.HandleBattlefieldStatus_Active);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlefieldStatusQueued(ClientVersionBuild build)
        {
            var bytes = new List<byte>(HeaderBytes());
            bytes.AddRange(BitConverter.GetBytes(0)); // AverageWaitTime
            bytes.AddRange(BitConverter.GetBytes(0)); // WaitTime
            bytes.AddRange(BitConverter.GetBytes(0)); // Unused920
            bytes.Add(0); // AsGroup + EligibleForMatchmaking + SuspendedQueue bits
            AssertParsed(build, bytes.ToArray(), 0x4C0002, V550BattlegroundHandler.HandleBattlefieldStatus_Queued);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlefieldStatusFailed(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // RequesterGuid
            bytes.AddRange(BitConverter.GetBytes(0)); // Id
            bytes.AddRange(BitConverter.GetBytes(0)); // Type
            bytes.AddRange(new byte[8]); // Time
            bytes.Add(0); // Unknown925 bit byte
            bytes.AddRange(new byte[8]); // PackedBattlegroundQueueTypeID
            bytes.AddRange(BitConverter.GetBytes(0)); // Reason
            bytes.AddRange(new byte[2]); // ClientID
            AssertParsed(build, bytes.ToArray(), 0x4C0004, V550BattlegroundHandler.HandleBattlefieldStatus_Failed);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRequestPvpRewardsResponse(ClientVersionBuild build)
        {
            // Eight ReadLfgPlayerQuestReward blocks: Mask, Money, XP, three zero counts, four zero flag bits.
            AssertParsed(build, new byte[8 * 22], 0x4C0017, V550BattlegroundHandler.HandleRequestPVPRewardsResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRequestScheduledPvpInfoResponseEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[] { 0 }, 0x4C0019, V550BattlegroundHandler.HandleRequestScheduledPvpInfoResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRequestScheduledPvpInfoResponseBrawl(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0x80); // HasBrawlInfo = true, HasSpecialEventInfo = false
            bytes.AddRange(BitConverter.GetBytes(0)); // PvpBrawlId
            bytes.AddRange(BitConverter.GetBytes(0)); // Time
            bytes.Add(0); // Started bit
            AssertParsed(build, bytes.ToArray(), 0x4C0019, V550BattlegroundHandler.HandleRequestScheduledPvpInfoResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRequestScheduledPvpInfoResponseBoth(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0xC0); // HasBrawlInfo = true, HasSpecialEventInfo = true
            bytes.AddRange(BitConverter.GetBytes(0)); // Brawl PvpBrawlId
            bytes.AddRange(BitConverter.GetBytes(0)); // Brawl Time
            bytes.Add(0); // Brawl Started bit
            bytes.AddRange(BitConverter.GetBytes(0)); // SpecialEvent PvpBrawlID
            bytes.AddRange(BitConverter.GetBytes(0)); // SpecialEvent AchievementId
            bytes.Add(0); // SpecialEvent CanQueue bit
            AssertParsed(build, bytes.ToArray(), 0x4C0019, V550BattlegroundHandler.HandleRequestScheduledPvpInfoResponse);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlefieldListEmpty(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // BattlemasterGuid
            bytes.AddRange(BitConverter.GetBytes(0)); // CurrentMaxInstanceIndex
            bytes.AddRange(BitConverter.GetBytes(0)); // BattlemasterListID
            bytes.Add(0); // MinLevel
            bytes.Add(0); // MaxLevel
            bytes.AddRange(BitConverter.GetBytes(0u)); // BattlefieldsCount = 0
            bytes.Add(0); // PvpAnywhere + HasRandomWinToday bits
            AssertParsed(build, bytes.ToArray(), 0x4C0005, V550BattlegroundHandler.HandleBattlefieldList);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlefieldListOneEntry(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // BattlemasterGuid
            bytes.AddRange(BitConverter.GetBytes(0)); // CurrentMaxInstanceIndex
            bytes.AddRange(BitConverter.GetBytes(0)); // BattlemasterListID
            bytes.Add(0); // MinLevel
            bytes.Add(0); // MaxLevel
            bytes.AddRange(BitConverter.GetBytes(1u)); // BattlefieldsCount = 1
            bytes.AddRange(BitConverter.GetBytes(0)); // Battlefield
            bytes.Add(0); // PvpAnywhere + HasRandomWinToday bits
            AssertParsed(build, bytes.ToArray(), 0x4C0005, V550BattlegroundHandler.HandleBattlefieldList);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPlayerPositionsEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, BitConverter.GetBytes(0), 0x4C0006, V550BattlegroundHandler.HandleBattlegroundPlayerPositions);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPlayerPositionsOneEntry(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // BattlegroundPlayerPositionCount
            bytes.AddRange(new byte[2]); // Guid
            bytes.AddRange(new byte[8]); // Pos (Vector2)
            bytes.Add(0); // IconID
            bytes.Add(0); // ArenaSlot
            AssertParsed(build, bytes.ToArray(), 0x4C0006, V550BattlegroundHandler.HandleBattlegroundPlayerPositions);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestRatedPvPInfo(ClientVersionBuild build)
        {
            // Nine brackets: 18 Int32 fields, one Byte enum, and one bit byte per bracket.
            AssertParsed(build, new byte[9 * 74], 0x4C000F, V550BattlegroundHandler.HandleRatedPvPInfo);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestInspectHonorStats(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // PlayerGUID
            bytes.Add(0); // LifetimeMaxRank
            bytes.AddRange(new byte[16]); // eight Int16 stats
            bytes.AddRange(new byte[24]); // six Int32 stats
            bytes.Add(0); // RankProgress
            AssertParsed(build, bytes.ToArray(), 0x4C0011, V550CharacterHandler.HandleInspectHonorStats);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlefieldStatusNone(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // RequesterGuid
            bytes.AddRange(BitConverter.GetBytes(0)); // Id
            bytes.AddRange(BitConverter.GetBytes(0)); // Type
            bytes.AddRange(new byte[8]); // Time
            bytes.Add(0x80); // Unknown925 bit
            AssertParsed(build, bytes.ToArray(), 0x4C0003, V550BattlegroundHandler.HandleBattlefieldStatus_None);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestCapturePointRemoved(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x4C0008, V550BattlegroundHandler.HandleCapturePointRemoved);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPlayerJoined(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x4C0009, V550BattlegroundHandler.HandleBattlegroundPlayerJoined);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPlayerLeft(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x4C000A, V550BattlegroundHandler.HandleBattlegroundPlayerJoined);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvpMatchStatistics(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0x00); // HasRatings = false
            bytes.AddRange(BitConverter.GetBytes(0u)); // StatisticsCount = 0
            bytes.AddRange(new byte[2]); // PlayerCount x 2
            AssertParsed(build, bytes.ToArray(), 0x4C0010, V550BattlegroundHandler.HandlePvpMatchStatistics);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvpLogData(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.Add(0x00); // HasRatings, HasNames, HasWinner all false
            bytes.AddRange(BitConverter.GetBytes(0u)); // StatisticsCount = 0
            bytes.AddRange(new byte[2]); // PlayerCount x 2
            AssertParsed(build, bytes.ToArray(), 0x4C0012, V550BattlegroundHandler.HandlePvPLogData);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvpOptionsEnabled(ClientVersionBuild build)
        {
            AssertParsed(build, new byte[2], 0x4C0016, V550BattlegroundHandler.HandlePVPOptionsEnabled);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestBattlegroundPoints(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes((short)0)); // Points
            bytes.Add(0x80); // Team bit
            AssertParsed(build, bytes.ToArray(), 0x4C002C, V550BattlegroundHandler.HandleBattlegroundPoints);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestMapObjectivesInitEmpty(ClientVersionBuild build)
        {
            AssertParsed(build, BitConverter.GetBytes(0), 0x4C002E, V550BattlegroundHandler.HandleMapObjectivesInit);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestMapObjectivesInitCapturePointState2(ClientVersionBuild build)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // CapturePointInfoCount
            bytes.AddRange(new byte[2]); // Guid
            bytes.AddRange(new byte[8]); // Pos (Vector2)
            bytes.Add(2); // State
            bytes.AddRange(new byte[8]); // CaptureTime
            bytes.AddRange(BitConverter.GetBytes(0u)); // CaptureTotalDuration
            AssertParsed(build, bytes.ToArray(), 0x4C002E, V550BattlegroundHandler.HandleMapObjectivesInit);
        }
    }
}
