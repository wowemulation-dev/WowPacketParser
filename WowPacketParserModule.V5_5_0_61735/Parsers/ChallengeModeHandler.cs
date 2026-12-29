using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V5_5_0_61735.Parsers
{
    public static class ChallengeModeHandler
    {
        public static void ReadChallengeModeAttempt(Packet packet, params object[] indexes)
        {
            packet.ReadUInt32("InstanceRealmAddress", indexes);
            packet.ReadUInt32("AttemptID", indexes);
            packet.ReadInt32("CompletionTime", indexes);
            packet.ReadPackedTime("CompletionDate", indexes);
            packet.ReadUInt32("MedalEarned", indexes);

            var int12 = packet.ReadUInt32("MembersCount", indexes);
            for (int i = 0; i < int12; i++)
            {
                packet.ReadUInt32("VirtualRealmAddress", indexes, i);
                packet.ReadUInt32("NativeRealmAddress", indexes, i);
                packet.ReadPackedGuid128("Guid", indexes, i);
                packet.ReadInt32("SpecializationID", indexes, i);
            }
        }

        [Parser(Opcode.SMSG_CHALLENGE_MODE_UPDATE_DEATH_COUNT)]
        public static void ChallengeModeUpdateDeathCount(Packet packet)
        {
            packet.ReadInt32("NewDeathCount");
        }

        [Parser(Opcode.SMSG_CHALLENGE_MODE_RESET)]
        public static void HandleChallengeModeReset(Packet packet)
        {
            packet.ReadUInt32<MapId>("MapID");
        }

        [Parser(Opcode.SMSG_CHALLENGE_MODE_REQUEST_LEADERS_RESULT)]
        public static void HandleChallengeModeRequestLeadersResult(Packet packet)
        {
            packet.ReadInt32("MapID");
            packet.ReadInt32("Unk");
            packet.ReadTime64("LastGuildUpdate");
            packet.ReadTime64("LastRealmUpdate");

            var int4 = packet.ReadInt32("GuildLeadersCount");
            var int9 = packet.ReadInt32("RealmLeadersCount");

            for (int i = 0; i < int4; i++)
               ReadChallengeModeAttempt(packet, i, "GuildLeaders");

            for (int i = 0; i < int9; i++)
                ReadChallengeModeAttempt(packet, i, "RealmLeaders");
        }

        [Parser(Opcode.SMSG_CHALLENGE_MODE_REQUEST_LEADERBOARD_RESULT, ClientBranch.MoP, ClientVersionBuild.V5_5_0_61735)]
        [Parser(Opcode.SMSG_CHALLENGE_MODE_REQUEST_LEADERBOARD_RESULT, ClientBranch.Classic, ClientVersionBuild.V1_15_8_63829)]
        [Parser(Opcode.SMSG_CHALLENGE_MODE_REQUEST_LEADERBOARD_RESULT, ClientBranch.TBC, ClientVersionBuild.V2_5_6_68502)]
        public static void HandleChallengeModeRequestLeaderboardResult(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt32("UnkUInt32_3");
            var count = packet.ReadUInt32("Count");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadUInt32("UnkUInt32_4", i);
                packet.ReadUInt32("UnkUInt32_5", i);
                packet.ReadUInt32("UnkUInt32_6", i);
                packet.ReadUInt32("UnkUInt32_7", i);
                packet.ReadUInt32("UnkUInt32_8", i);
                var nestedCount = packet.ReadUInt32("NestedCount", i);
                for (var j = 0u; j < nestedCount; ++j)
                {
                    packet.ReadUInt32("UnkUInt32_9", i, j);
                    packet.ReadUInt32("UnkUInt32_10", i, j);
                    packet.ReadPackedGuid128("Guid", i, j);
                    packet.ReadUInt32("UnkUInt32_11", i, j);
                }
            }
        }

        [Parser(Opcode.CMSG_RESET_CHALLENGE_MODE)]
        public static void HandleChallengeModeZero(Packet packet)
        {
        }
    }
}
