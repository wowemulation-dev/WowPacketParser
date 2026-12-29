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
    public class V550GuildAchievementValidationTest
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

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestAllGuildAchievementsOneEntry(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // EarnedAchievementCount
            bytes.AddRange(BitConverter.GetBytes(1234)); // Id
            bytes.AddRange(BitConverter.GetBytes(5678u)); // Date packed time
            bytes.AddRange(new byte[2]); // Owner empty PackedGuid128
            bytes.AddRange(BitConverter.GetBytes(0)); // VirtualRealmAddress
            bytes.AddRange(BitConverter.GetBytes(0)); // NativeRealmAddress
            var data = bytes.ToArray();
            var packet = NewPacket(data, 0x520000);

            V550GuildHandler.HandleGuildAchievementData(packet);

            Assert.That(packet.Position, Is.EqualTo(data.Length));
        }

        private static byte[] BuildAchievementEventResponse()
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // empty PackedGuid128 GuildGUID
            bytes.AddRange(BitConverter.GetBytes(1234u)); // AchievementID
            bytes.AddRange(BitConverter.GetBytes(5678u)); // PackedTime
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildAchievementEarned(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildAchievementEventResponse();
            var packet = NewPacket(bytes, 0x52000C);

            V550GuildHandler.HandleGuildAchievementEarned(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735)]
        [TestCase(ClientVersionBuild.V1_15_9_69722)]
        [TestCase(ClientVersionBuild.V2_5_5_65417)]
        [TestCase(ClientVersionBuild.V2_5_5_68101)]
        [TestCase(ClientVersionBuild.V2_5_6_68502)]
        [TestCase(ClientVersionBuild.V2_5_6_70006)]
        [TestCase(ClientVersionBuild.V5_5_4_70032)]
        public void TestGuildAchievementDeleted(ClientVersionBuild build)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildAchievementEventResponse();
            var packet = NewPacket(bytes, 0x52000D);

            V550GuildHandler.HandleGuildAchievementDeleted(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildAchievementMembersResponse(uint memberCount)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[2]); // empty PackedGuid128 GuildGUID
            bytes.AddRange(BitConverter.GetBytes(1234u)); // AchievementID
            bytes.AddRange(BitConverter.GetBytes(memberCount)); // MemberCount
            for (var i = 0; i < memberCount; ++i)
                bytes.AddRange(new byte[2]); // empty PackedGuid128 MemberGUID
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V5_5_0_61735, 0u)]
        [TestCase(ClientVersionBuild.V5_5_0_61735, 1u)]
        [TestCase(ClientVersionBuild.V1_15_9_69722, 1u)]
        [TestCase(ClientVersionBuild.V2_5_5_65417, 1u)]
        [TestCase(ClientVersionBuild.V2_5_5_68101, 1u)]
        [TestCase(ClientVersionBuild.V2_5_6_68502, 1u)]
        [TestCase(ClientVersionBuild.V2_5_6_70006, 1u)]
        [TestCase(ClientVersionBuild.V5_5_4_70032, 1u)]
        public void TestGuildAchievementMembers(ClientVersionBuild build, uint memberCount)
        {
            ClientVersion.SetVersion(build);
            ClientLocale.SetLocale("enUS");
            var bytes = BuildAchievementMembersResponse(memberCount);
            var packet = NewPacket(bytes, 0x52000F);

            V550GuildHandler.HandleGuildAchievementMembers(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
