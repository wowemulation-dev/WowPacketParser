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
    public class V550GuildRosterMemberValidationTest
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

        private static byte[] BuildGuildRoster(bool modernMember)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(0u)); // NumAccounts
            bytes.AddRange(BitConverter.GetBytes(0u)); // CreateDate
            bytes.AddRange(BitConverter.GetBytes(0u)); // GuildFlags
            bytes.AddRange(BitConverter.GetBytes(1u)); // MemberDataCount
            bytes.AddRange(new byte[3]); // 11-bit welcome length + 11-bit info length

            bytes.AddRange(new byte[2]); // Guid
            bytes.AddRange(BitConverter.GetBytes(0u)); // RankID
            bytes.AddRange(BitConverter.GetBytes(0u)); // AreaID
            bytes.AddRange(BitConverter.GetBytes(0u)); // PersonalAchievementPoints
            bytes.AddRange(BitConverter.GetBytes(0u)); // GuildReputation
            bytes.AddRange(BitConverter.GetBytes(0f)); // LastSave
            for (var j = 0; j < 2; ++j)
            {
                bytes.AddRange(BitConverter.GetBytes(0u)); // DbID
                bytes.AddRange(BitConverter.GetBytes(0u)); // Rank
                bytes.AddRange(BitConverter.GetBytes(0u)); // Step
            }
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.Add(0); // Status
            bytes.Add(0); // Level
            bytes.Add(0); // ClassID
            bytes.Add(0); // Gender
            bytes.AddRange(BitConverter.GetBytes(0UL)); // GuildClubMemberID
            bytes.Add(0); // RaceID
            if (modernMember)
                bytes.AddRange(BitConverter.GetBytes(0u)); // UnkUInt32
            bytes.AddRange(new byte[3]); // 6-bit name + 8-bit note + 8-bit officer note + bit

            bytes.AddRange(BitConverter.GetBytes(0f)); // OverallScoreCurrentSeason
            bytes.AddRange(BitConverter.GetBytes(0f)); // LadderScoreCurrentSeason
            bytes.AddRange(BitConverter.GetBytes(0u)); // RunCount

            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735, false)]
        [TestCase(ClientVersionBuild.V1_15_7_62797, false)]
        [TestCase(ClientVersionBuild.V1_15_7_63696, false)]
        [TestCase(ClientVersionBuild.V1_15_8_63829, true)]
        [TestCase(ClientVersionBuild.V1_15_8_66564, true)]
        [TestCase(ClientVersionBuild.V1_15_9_69722, true)]
        [TestCase(ClientVersionBuild.V2_5_5_65417, true)]
        [TestCase(ClientVersionBuild.V2_5_5_68101, true)]
        [TestCase(ClientVersionBuild.V2_5_6_68502, true)]
        [TestCase(ClientVersionBuild.V2_5_6_70006, true)]
        [TestCase(ClientVersionBuild.V5_5_4_70032, true)]
        public void TestGuildRosterOneMember(ClientVersionBuild build, bool modernMember)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildGuildRoster(modernMember);
            var packet = NewPacket(bytes, 0x520003);

            V550GuildHandler.HandleGuildRoster(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
