using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V1132GuildHandler = WowPacketParserModule.V1_13_2_31446.Parsers.GuildHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V1132GuildRosterTest
    {
        [TearDown]
        public void TearDown()
        {
            ClientVersion.SetVersion(ClientVersionBuild.V3_3_3_11685);
        }

        private static byte[] BuildGuildRoster1132()
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1)); // NumAccounts
            bytes.AddRange(BitConverter.GetBytes(0)); // CreateDate PackedTime
            bytes.AddRange(BitConverter.GetBytes(0)); // GuildFlags
            bytes.AddRange(BitConverter.GetBytes(1u)); // MemberDataCount
            bytes.AddRange(new byte[3]); // welcome/info lengths (21 bits)

            // One member entry
            bytes.AddRange(new byte[2]); // Guid PackedGuid128
            bytes.AddRange(new byte[16]); // RankID, AreaID, PersonalAchievementPoints, GuildReputation
            bytes.AddRange(BitConverter.GetBytes(0f)); // LastSave
            bytes.AddRange(new byte[24]); // 2 x (DbID, Rank, Step)
            bytes.AddRange(BitConverter.GetBytes(0u)); // VirtualRealmAddress
            bytes.AddRange(new byte[4]); // Status, Level, ClassID, Gender
            bytes.AddRange(new byte[3]); // nameLen/noteLen/officersNoteLen + Authenticated/SorEligible
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V1_13_2_31446)]
        [TestCase(ClientVersionBuild.V1_13_2_32600)]
        [TestCase(ClientVersionBuild.V1_13_5_35100)]
        [TestCase(ClientVersionBuild.V1_13_5_36035)]
        [TestCase(ClientVersionBuild.V1_13_5_36325)]
        [TestCase(ClientVersionBuild.V1_13_6_36714)]
        [TestCase(ClientVersionBuild.V1_13_6_37497)]
        [TestCase(ClientVersionBuild.V1_13_7_38363)]
        [TestCase(ClientVersionBuild.V1_13_7_39692)]
        [TestCase(ClientVersionBuild.V1_13_3_32790)]
        [TestCase(ClientVersionBuild.V1_13_3_33526)]
        [TestCase(ClientVersionBuild.V1_13_4_33598)]
        [TestCase(ClientVersionBuild.V1_13_4_33920)]
        public void TestGuildRoster1132Schema(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            byte[] bytes = BuildGuildRoster1132();
            var packet = new Packet(bytes, 0x29BB, DateTime.UtcNow,
                Direction.ServerToClient, 0, new StringBuilder(), "test");

            V1132GuildHandler.HandleGuildRoster(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
