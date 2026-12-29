using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using V440BattlegroundHandler = WowPacketParserModule.V4_4_0_54481.Parsers.BattlegroundHandler;
using V440GuildHandler = WowPacketParserModule.V4_4_0_54481.Parsers.GuildHandler;
using V440MiscellaneousHandler = WowPacketParserModule.V4_4_0_54481.Parsers.MiscellaneousHandler;
using V440CalenderHandler = WowPacketParserModule.V4_4_0_54481.Parsers.CalenderHandler;

namespace WowPacketParser.Tests
{
    [TestFixture]
    public class V440SchemaSplitTest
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

        private static byte[] BuildPvpRewardsPacket(int rewardCount)
        {
            var bytes = new List<byte>();
            for (var i = 0; i < rewardCount; i++)
            {
                bytes.Add(0); // Mask
                bytes.AddRange(new byte[20]); // RewardMoney, RewardXP, three counts
                bytes.Add(0); // four false reward bits
            }
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V4_4_0_54481, 4)]
        [TestCase(ClientVersionBuild.V4_4_0_54525, 4)]
        [TestCase(ClientVersionBuild.V4_4_0_54558, 8)]
        [TestCase(ClientVersionBuild.V4_4_0_54647, 8)]
        [TestCase(ClientVersionBuild.V4_4_0_54670, 8)]
        [TestCase(ClientVersionBuild.V4_4_0_55006, 8)]
        [TestCase(ClientVersionBuild.V4_4_0_57244, 8)]
        public void TestRequestPvpRewardsResponseRewardCount(ClientVersionBuild build, int rewardCount)
        {
            ClientVersion.SetVersion(build);
            var bytes = BuildPvpRewardsPacket(rewardCount);
            var packet = NewPacket(bytes, 0x2939);

            V440BattlegroundHandler.HandleRequestPVPRewardsResponse(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildGuildRanksPacket(int tabCount)
        {
            var bytes = new List<byte>();
            bytes.AddRange(BitConverter.GetBytes(1u)); // Count
            bytes.Add(1); // RankID
            bytes.AddRange(new byte[12]); // RankOrder, Flags, WithdrawGoldLimit
            bytes.AddRange(new byte[8 * tabCount]); // TabFlags + TabWithdrawItemLimit per tab
            bytes.Add(0); // 7-bit zero RankName length
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V4_4_0_54481, 6)]
        [TestCase(ClientVersionBuild.V4_4_0_54525, 6)]
        [TestCase(ClientVersionBuild.V4_4_0_54558, 6)]
        [TestCase(ClientVersionBuild.V4_4_0_54647, 6)]
        [TestCase(ClientVersionBuild.V4_4_0_54670, 8)]
        [TestCase(ClientVersionBuild.V4_4_0_54851, 8)]
        [TestCase(ClientVersionBuild.V4_4_0_55006, 8)]
        [TestCase(ClientVersionBuild.V4_4_0_57244, 8)]
        public void TestGuildRanksTabCount(ClientVersionBuild build, int tabCount)
        {
            ClientVersion.SetVersion(build);
            var bytes = BuildGuildRanksPacket(tabCount);
            var packet = NewPacket(bytes, 0x29C9);

            V440GuildHandler.HandleGuildRankServer434(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildFeatureSystemStatusPacket(bool hasAddedBit)
        {
            var bytes = new List<byte>();
            bytes.Add(0); // ComplaintStatus
            bytes.AddRange(new byte[8]); // CfgRealmID, CfgRealmRecID
            bytes.AddRange(new byte[20]); // RAFSystem
            bytes.AddRange(new byte[4]); // TokenPollTimeSeconds
            bytes.AddRange(new byte[4]); // KioskSessionMinutes
            bytes.AddRange(new byte[8]); // TokenBalanceAmount
            bytes.AddRange(new byte[4]); // BpayStoreProductDeliveryDelay
            bytes.AddRange(new byte[4]); // ClubsPresenceUpdateTimer
            bytes.AddRange(new byte[4]); // HiddenUIClubsPresenceUpdateTimer
            bytes.AddRange(new byte[4]); // ActiveSeason
            bytes.AddRange(new byte[4]); // GameRuleValuesCount
            bytes.AddRange(new byte[2]); // MaxPlayerNameQueriesPerPacket
            bytes.AddRange(new byte[2]); // PlayerNameQueryTelemetryInterval
            bytes.AddRange(new byte[4]); // PlayerNameQueryInterval
            bytes.AddRange(new byte[12]); // AddonChatThrottle

            // Bit block before Unknown1027: 48 bits before length pre-54670,
            // 49 bits when the added boolean bit is present.
            var bits = new byte[7];
            bits[6] = hasAddedBit ? (byte)0x40 : (byte)0x80;
            bytes.AddRange(bits);

            bytes.Add(0); // QuickJoinConfig ToastsDisabled bit
            bytes.AddRange(new byte[22 * 4]); // 22 QuickJoinConfig floats

            bytes.AddRange(new byte[64]); // Unknown1027 string (length 64)

            bytes.Add(0); // VoiceChatManagerSettings IsSquelched bit
            bytes.AddRange(new byte[4]); // two empty PackedGuid128 values
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V4_4_0_54481, false)]
        [TestCase(ClientVersionBuild.V4_4_0_54525, false)]
        [TestCase(ClientVersionBuild.V4_4_0_54558, false)]
        [TestCase(ClientVersionBuild.V4_4_0_54670, true)]
        [TestCase(ClientVersionBuild.V4_4_0_54851, true)]
        [TestCase(ClientVersionBuild.V4_4_0_55006, true)]
        [TestCase(ClientVersionBuild.V4_4_0_57244, true)]
        public void TestFeatureSystemStatusBitLayout(ClientVersionBuild build, bool hasAddedBit)
        {
            ClientVersion.SetVersion(build);
            var bytes = BuildFeatureSystemStatusPacket(hasAddedBit);
            var packet = NewPacket(bytes, 0x25C1);

            V440MiscellaneousHandler.HandleFeatureSystemStatus(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }

        private static byte[] BuildCalendarInviteAlertPacket(bool hasUnknownBit)
        {
            var bytes = new List<byte>();
            bytes.AddRange(new byte[8]); // EventID
            bytes.AddRange(new byte[4]); // Date
            bytes.AddRange(new byte[4]); // Flags
            bytes.Add(0); // EventType
            bytes.AddRange(new byte[4]); // TextureID
            bytes.AddRange(new byte[8]); // EventClubID
            bytes.AddRange(new byte[8]); // InviteID
            bytes.Add(0); // Status
            bytes.Add(0); // ModeratorStatus
            bytes.AddRange(new byte[2]); // empty PackedGuid128
            bytes.AddRange(new byte[2]); // empty PackedGuid128
            bytes.Add(0); // EventNameLength (8 bits)
            if (hasUnknownBit)
                bytes.Add(0); // Unknown_1100 bit
            return bytes.ToArray();
        }

        [TestCase(ClientVersionBuild.V4_4_0_54481, false)]
        [TestCase(ClientVersionBuild.V4_4_0_54525, false)]
        [TestCase(ClientVersionBuild.V4_4_0_54558, false)]
        [TestCase(ClientVersionBuild.V4_4_0_54647, false)]
        [TestCase(ClientVersionBuild.V4_4_0_54670, false)]
        [TestCase(ClientVersionBuild.V4_4_0_54851, false)]
        [TestCase(ClientVersionBuild.V4_4_0_55006, true)]
        [TestCase(ClientVersionBuild.V4_4_0_55460, true)]
        [TestCase(ClientVersionBuild.V4_4_0_57244, true)]
        public void TestCalendarInviteAlertUnknownBit(ClientVersionBuild build, bool hasUnknownBit)
        {
            ClientVersion.SetVersion(build);
            var bytes = BuildCalendarInviteAlertPacket(hasUnknownBit);
            var packet = NewPacket(bytes, 0x2696);

            V440CalenderHandler.HandleCalendarEventInviteAlert(packet);

            Assert.That(packet.Position, Is.EqualTo(bytes.Length));
        }
    }
}
