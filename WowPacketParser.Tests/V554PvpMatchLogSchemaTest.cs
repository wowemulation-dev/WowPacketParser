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
    public class V554PvpMatchLogSchemaTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static void AssertParsed(int opcode, byte[] bytes, Action<Packet> handler)
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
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
                bytes.AddRange(BitConverter.GetBytes((int)(100 + i)));
                bytes.AddRange(BitConverter.GetBytes((int)(200 + i)));
            }
            bytes.Add(flags);
            if ((flags & 0x40) != 0)
            {
                bytes.AddRange(BitConverter.GetBytes(10u));
                bytes.AddRange(BitConverter.GetBytes(11u));
                bytes.AddRange(BitConverter.GetBytes(12u));
            }
            if ((flags & 0x20) != 0)
                bytes.AddRange(BitConverter.GetBytes(13u));
            if ((flags & 0x10) != 0)
                bytes.AddRange(BitConverter.GetBytes(14));
            if ((flags & 0x08) != 0)
                bytes.AddRange(BitConverter.GetBytes(15u));
            if ((flags & 0x04) != 0)
                bytes.AddRange(BitConverter.GetBytes(16));
            if ((flags & 0x02) != 0)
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
                bytes.AddRange(BitConverter.GetBytes(300u + i));
            bytes.Add(flags);
            if ((flags & 0x20) != 0)
            {
                bytes.AddRange(BitConverter.GetBytes(20u));
                bytes.AddRange(BitConverter.GetBytes(21u));
                bytes.AddRange(BitConverter.GetBytes(22u));
            }
            if ((flags & 0x10) != 0)
                bytes.AddRange(BitConverter.GetBytes(23u));
            if ((flags & 0x08) != 0)
                bytes.AddRange(BitConverter.GetBytes(24));
            if ((flags & 0x04) != 0)
                bytes.AddRange(BitConverter.GetBytes(25u));
            if ((flags & 0x02) != 0)
                bytes.AddRange(BitConverter.GetBytes(26));
        }

        [Test]
        public void TestRatedPvpInfo()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandleRatedPvPInfo",
                Opcode.SMSG_RATED_PVP_INFO), Is.True);

            var bytes = new List<byte>();
            for (int bracket = 0; bracket < 9; bracket++)
            {
                for (int field = 0; field < 18; field++)
                    bytes.AddRange(BitConverter.GetBytes(bracket * 100 + field));
                bytes.Add((byte)bracket); // BestSeasonPvpTierEnum
                bytes.Add((byte)(bracket % 2 == 0 ? 0x80 : 0x00)); // Disqualified bit7
            }
            AssertParsed(0x4C000F, bytes.ToArray(), V550BattlegroundHandler.HandleRatedPvPInfo);
        }

        [Test]
        public void TestPvpMatchStatisticsRatingsAndBranches()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandlePvpMatchStatistics",
                Opcode.SMSG_PVP_MATCH_STATISTICS), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x80); // HasRatings
            bytes.AddRange(BitConverter.GetBytes(2u)); // statisticsCount
            bytes.Add(1); // PlayerCount[0]
            bytes.Add(2); // PlayerCount[1]
            for (uint i = 1; i <= 6; i++)
                bytes.AddRange(BitConverter.GetBytes(i));
            AppendMatchStatisticsRecord(bytes, 0xFE, 1);
            AppendMatchStatisticsRecord(bytes, 0x80, 0);
            AssertParsed(0x4C0010, bytes.ToArray(), V550BattlegroundHandler.HandlePvpMatchStatistics);
        }

        [Test]
        public void TestPvpMatchStatisticsNoRatingsMinimal()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandlePvpMatchStatistics",
                Opcode.SMSG_PVP_MATCH_STATISTICS), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x00); // HasRatings false
            bytes.AddRange(BitConverter.GetBytes(1u));
            bytes.Add(0);
            bytes.Add(0);
            AppendMatchStatisticsRecord(bytes, 0x00, 0);
            AssertParsed(0x4C0010, bytes.ToArray(), V550BattlegroundHandler.HandlePvpMatchStatistics);
        }

        [Test]
        public void TestPvpLogDataNamesRatingsWinner()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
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
                bytes.AddRange(BitConverter.GetBytes(i));
            bytes.AddRange(BitConverter.GetBytes(9u)); // Winner
            AppendLogRecord(bytes, 0xFE, 1);
            AssertParsed(0x4C0012, bytes.ToArray(), V550BattlegroundHandler.HandlePvPLogData);
        }

        [Test]
        public void TestPvpLogDataMinimal()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V5_5_4_70032);
            Assert.That(HasRegisteredParser("HandlePvPLogData",
                Opcode.SMSG_PVP_LOG_DATA), Is.True);

            var bytes = new List<byte>();
            bytes.Add(0x00);
            bytes.AddRange(BitConverter.GetBytes(1u));
            bytes.Add(0);
            bytes.Add(0);
            AppendLogRecord(bytes, 0x00, 0);
            AssertParsed(0x4C0012, bytes.ToArray(), V550BattlegroundHandler.HandlePvPLogData);
        }
    }
}
