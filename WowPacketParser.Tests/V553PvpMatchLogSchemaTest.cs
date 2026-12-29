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

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V553PvpMatchLogSchemaTest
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
            var method = typeof(V550BattlegroundHandler).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            Assert.That(method, Is.Not.Null);
            return method.GetCustomAttributes(typeof(ParserAttribute), false)
                .Cast<ParserAttribute>()
                .Any(attr => attr.Opcode == opcode);
        }

        private static void AppendMatchStatisticsRecord(List<byte> bytes, byte flags, uint statsCount)
        {
            bytes.AddRange(new byte[2]); // PlayerGUID PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(1u)); // Kills
            bytes.AddRange(BitConverter.GetBytes(2)); // Faction
            bytes.AddRange(BitConverter.GetBytes(3u)); // DamageDone
            bytes.AddRange(BitConverter.GetBytes(4u)); // HealingDone
            bytes.AddRange(BitConverter.GetBytes(statsCount)); // StatsCount
            bytes.AddRange(BitConverter.GetBytes(5)); // PrimaryTalentTree
            bytes.Add((byte)1); // Sex
            bytes.Add((byte)2); // Race
            bytes.Add((byte)3); // Class
            bytes.AddRange(BitConverter.GetBytes(6)); // CreatureID
            bytes.AddRange(BitConverter.GetBytes(7)); // HonorLevel
            bytes.AddRange(BitConverter.GetBytes(8)); // Role
            for (uint i = 0; i < statsCount; i++)
            {
                bytes.AddRange(BitConverter.GetBytes((int)(100 + i))); // PvpStatID
                bytes.AddRange(BitConverter.GetBytes((int)(200 + i))); // PvpStatValue
            }
            bytes.Add(flags);
            if ((flags & 0x40) != 0) // HasHonor
            {
                bytes.AddRange(BitConverter.GetBytes(10u)); // HonorKills
                bytes.AddRange(BitConverter.GetBytes(11u)); // Deaths
                bytes.AddRange(BitConverter.GetBytes(12u)); // ContributionPoints
            }
            if ((flags & 0x20) != 0) // HasPreMatchRating
                bytes.AddRange(BitConverter.GetBytes(13u));
            if ((flags & 0x10) != 0) // HasRatingChange
                bytes.AddRange(BitConverter.GetBytes(14));
            if ((flags & 0x08) != 0) // HasPreMatchMMR
                bytes.AddRange(BitConverter.GetBytes(15u));
            if ((flags & 0x04) != 0) // HasMmrChange
                bytes.AddRange(BitConverter.GetBytes(16));
            if ((flags & 0x02) != 0) // HasPostMatchMMR
                bytes.AddRange(BitConverter.GetBytes(17u));
        }

        private static void AppendLogRecord(List<byte> bytes, byte flags, uint statsCount)
        {
            bytes.AddRange(new byte[2]); // PlayerGUID PackedGuid128 zero mask
            bytes.AddRange(BitConverter.GetBytes(1u)); // Kills
            bytes.AddRange(BitConverter.GetBytes(2u)); // DamageDone
            bytes.AddRange(BitConverter.GetBytes(3u)); // HealingDone
            bytes.AddRange(BitConverter.GetBytes(statsCount)); // StatsCount
            bytes.AddRange(BitConverter.GetBytes(4)); // PrimaryTalentTree
            bytes.Add((byte)1); // Sex
            bytes.Add((byte)2); // Race
            bytes.Add((byte)3); // Class
            bytes.AddRange(BitConverter.GetBytes(5)); // CreatureID
            bytes.AddRange(BitConverter.GetBytes(6)); // HonorLevel
            bytes.AddRange(BitConverter.GetBytes(7)); // Role
            for (uint i = 0; i < statsCount; i++)
                bytes.AddRange(BitConverter.GetBytes(300u + i)); // Stat
            bytes.Add(flags);
            if ((flags & 0x20) != 0) // HasHonor
            {
                bytes.AddRange(BitConverter.GetBytes(20u)); // HonorKills
                bytes.AddRange(BitConverter.GetBytes(21u)); // Deaths
                bytes.AddRange(BitConverter.GetBytes(22u)); // ContributionPoints
            }
            if ((flags & 0x10) != 0) // HasPreMatchRating
                bytes.AddRange(BitConverter.GetBytes(23u));
            if ((flags & 0x08) != 0) // HasRatingChange
                bytes.AddRange(BitConverter.GetBytes(24));
            if ((flags & 0x04) != 0) // HasPreMatchMMR
                bytes.AddRange(BitConverter.GetBytes(25u));
            if ((flags & 0x02) != 0) // HasMmrChange
                bytes.AddRange(BitConverter.GetBytes(26));
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvpMatchStatisticsRatingsAndBranches(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandlePvpMatchStatistics",
                Opcode.SMSG_PVP_MATCH_STATISTICS), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x80); // HasRatings
            bytes.AddRange(BitConverter.GetBytes(2u)); // statisticsCount
            bytes.Add(1); // PlayerCount[0]
            bytes.Add(2); // PlayerCount[1]
            for (uint i = 1; i <= 6; i++)
                bytes.AddRange(BitConverter.GetBytes(i)); // RatingData
            AppendMatchStatisticsRecord(bytes, 0xFE, 1); // all conditional branches
            AppendMatchStatisticsRecord(bytes, 0x80, 0); // IsInWorld only
            AssertParsed(build, 0x400010, bytes.ToArray(), V550BattlegroundHandler.HandlePvpMatchStatistics);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvpMatchStatisticsNoRatingsMinimal(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandlePvpMatchStatistics",
                Opcode.SMSG_PVP_MATCH_STATISTICS), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x00); // HasRatings false
            bytes.AddRange(BitConverter.GetBytes(1u)); // statisticsCount
            bytes.Add(0); // PlayerCount[0]
            bytes.Add(0); // PlayerCount[1]
            AppendMatchStatisticsRecord(bytes, 0x00, 0);
            AssertParsed(build, 0x400010, bytes.ToArray(), V550BattlegroundHandler.HandlePvpMatchStatistics);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvpLogDataNamesRatingsWinner(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandlePvPLogData",
                Opcode.SMSG_PVP_LOG_DATA), Is.True);

            const int len0 = 5;
            const int len1 = 5;
            var bytes = new List<byte>();
            bytes.Add(0xE0); // HasRatings, HasNames, HasWinner
            bytes.Add((byte)(((len0 & 0x7F) << 1) | ((len1 >> 6) & 1)));
            bytes.Add((byte)((len1 & 0x3F) << 2));
            bytes.AddRange(new byte[2]); // PlayerGUID[0]
            bytes.AddRange(Encoding.ASCII.GetBytes("Alpha"));
            bytes.AddRange(new byte[2]); // PlayerGUID[1]
            bytes.AddRange(Encoding.ASCII.GetBytes("Bravo"));
            bytes.AddRange(BitConverter.GetBytes(1u)); // statisticsCount
            bytes.Add(1); // PlayerCount[0]
            bytes.Add(2); // PlayerCount[1]
            for (uint i = 1; i <= 6; i++)
                bytes.AddRange(BitConverter.GetBytes(i)); // team ratings
            bytes.AddRange(BitConverter.GetBytes(9u)); // Winner
            AppendLogRecord(bytes, 0xFE, 1); // all conditional branches
            AssertParsed(build, 0x400012, bytes.ToArray(), V550BattlegroundHandler.HandlePvPLogData);
        }

        [TestCaseSource(nameof(Builds))]
        public void TestPvpLogDataMinimal(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            Assert.That(HasRegisteredParser("HandlePvPLogData",
                Opcode.SMSG_PVP_LOG_DATA), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x00); // no ratings, names, or winner
            bytes.AddRange(BitConverter.GetBytes(1u)); // statisticsCount
            bytes.Add(0); // PlayerCount[0]
            bytes.Add(0); // PlayerCount[1]
            AppendLogRecord(bytes, 0x00, 0);
            AssertParsed(build, 0x400012, bytes.ToArray(), V550BattlegroundHandler.HandlePvPLogData);
        }
    }
}
