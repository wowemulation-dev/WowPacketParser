using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class BattlegroundHandler
    {
        public static void ReadHonorData(Packet packet, params object[] idx)
        {
            packet.ReadUInt32("HonorKills", idx);
            packet.ReadUInt32("Deaths", idx);
            packet.ReadUInt32("ContributionPoints", idx);
        }

        public static void ReadRatedPvpBracketInfo(Packet packet, params object[] idx)
        {
            packet.ReadInt32("PersonalRating", idx);
            packet.ReadInt32("Ranking", idx);
            packet.ReadInt32("SeasonPlayed", idx);
            packet.ReadInt32("SeasonWon", idx);
            packet.ReadInt32("WeeklyPlayed", idx);
            packet.ReadInt32("WeeklyWon", idx);
            packet.ReadInt32("WeeklyBest", idx);
            packet.ReadInt32("SeasonBest", idx);
            packet.ReadInt32("LastWeeksBestRating", idx);
            packet.ReadInt32("PvpTierID", idx);
            packet.ReadInt32("Unused1", idx);
            packet.ReadInt32("Unused2", idx);
            packet.ReadInt32("Unused3", idx);
            packet.ReadInt32("Unused4", idx);
            packet.ReadInt32("Unused5", idx);
            packet.ResetBitReader();
            packet.ReadBit("Disqualified", idx);
        }

        public static void ReadRatedPvpBracketInfo344(Packet packet, params object[] idx)
        {
            packet.ReadInt32("PersonalRating", idx);
            packet.ReadInt32("Ranking", idx);
            packet.ReadInt32("SeasonPlayed", idx);
            packet.ReadInt32("SeasonWon", idx);
            packet.ReadInt32("Unused1", idx);
            packet.ReadInt32("Unused2", idx);
            packet.ReadInt32("WeeklyPlayed", idx);
            packet.ReadInt32("WeeklyWon", idx);
            packet.ReadInt32("RoundsSeasonPlayed", idx);
            packet.ReadInt32("RoundsSeasonWon", idx);
            packet.ReadInt32("RoundsWeeklyPlayed", idx);
            packet.ReadInt32("RoundsWeeklyWon", idx);
            packet.ReadInt32("BestWeeklyRating", idx);
            packet.ReadInt32("LastWeeksBestRating", idx);
            packet.ReadInt32("BestSeasonRating", idx);
            packet.ReadInt32("PvpTierID", idx);
            packet.ReadInt32("Unused3", idx);
            packet.ReadInt32("Unused4", idx);
            packet.ReadInt32("Rank", idx);
            packet.ResetBitReader();
            packet.ReadBit("Disqualified", idx);
        }

        public static void ReadPvPMatchPlayerStatistics(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("PlayerGUID", idx);
            packet.ReadUInt32("Kills", idx);
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                packet.ReadUInt32("Faction", idx);
            packet.ReadUInt32("DamageDone", idx);
            packet.ReadUInt32("HealingDone", idx);
            var statsCount = packet.ReadUInt32("StatsCount", idx);
            packet.ReadInt32("PrimaryTalentTree", idx);
            packet.ReadByteE<Gender>("Sex", idx);
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
            {
                packet.ReadByteE<Race>("Race", idx);
                packet.ReadByteE<Class>("Class", idx);
            }
            else
            {
                packet.ReadInt32E<Race>("Race", idx);
                packet.ReadInt32E<Class>("Class", idx);
            }
            packet.ReadInt32("CreatureID", idx);
            packet.ReadInt32("HonorLevel", idx);
            packet.ReadInt32("Role", idx);

            for (int i = 0; i < statsCount; i++)
            {
                packet.ReadInt32("PvpStatID", i, idx);
                packet.ReadInt32("PvpStatValue", i, idx);
            }

            packet.ResetBitReader();

            if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                packet.ReadBit("Faction", idx);
            packet.ReadBit("IsInWorld", idx);

            var hasHonor = packet.ReadBit("HasHonor", idx);
            var hasPreMatchRating = packet.ReadBit("HasPreMatchRating", idx);
            var hasRatingChange = packet.ReadBit("HasRatingChange", idx);
            var hasPreMatchMMR = packet.ReadBit("HasPreMatchMMR", idx);
            var hasMmrChange = packet.ReadBit("HasMmrChange", idx);
            var hasPostMatchMMR = false;
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_2_50063))
                hasPostMatchMMR = packet.ReadBit("HasPostMatchMMR", idx);

            packet.ResetBitReader();

            if (hasHonor)
                ReadHonorData(packet, "Honor", idx);

            if (hasPreMatchRating)
                packet.ReadUInt32("PreMatchRating", idx);

            if (hasRatingChange)
                packet.ReadInt32("RatingChange", idx);

            if (hasPreMatchMMR)
                packet.ReadUInt32("PreMatchMMR", idx);

            if (hasMmrChange)
                packet.ReadInt32("MmrChange", idx);

            if (hasPostMatchMMR)
                packet.ReadUInt32("PostMatchMMR", idx);
        }

        public static void ReadPvpMatchStatistics(Packet packet)
        {
            var hasRatings = packet.ReadBit("HasRatings");
            var statisticsCount = packet.ReadUInt32("StatisticsCount");

            for (int i = 0; i < 2; i++)
                packet.ReadByte("PlayerCount", i);

            if (hasRatings)
            {
                for (int i = 0; i < 2; i++)
                {
                    packet.ReadInt32("Prematch", i);
                    packet.ReadInt32("Postmatch", i);
                    packet.ReadInt32("PrematchMMR", i);
                }
            }

            for (int i = 0; i < statisticsCount; i++)
                ReadPvPMatchPlayerStatistics(packet, "Statistics", i);
        }

        [Parser(Opcode.SMSG_PVP_MATCH_STATISTICS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandlePvpMatchStatistics(Packet packet)
        {
            ReadPvpMatchStatistics(packet);
        }

        [Parser(Opcode.SMSG_PVP_MATCH_SET_STATE, ClientBranch.WotLK, ClientVersionBuild.V3_4_3_51505)]
        public static void HandlePvpMatchSetState(Packet packet)
        {
            packet.ReadToEnd();
        }

        [Parser(Opcode.SMSG_PVP_MATCH_COMPLETE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandlePvpMatchComplete(Packet packet)
        {
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                packet.ReadUInt32("Winner");
            else
                packet.ReadByte("Winner");
            packet.ReadUInt64("Duration");
            var hasLogData = packet.ReadBit("HasLogData");
            packet.ReadBits("Unk", 2);
            packet.ResetBitReader();

            if (hasLogData)
                ReadPvpMatchStatistics(packet);
        }

        [Parser(Opcode.SMSG_SEASON_INFO, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleSeasonInfo(Packet packet)
        {
            packet.ReadInt32("MythicPlusDisplaySeasonID");
            packet.ReadInt32("MythicPlusMilestoneSeasonID");
            packet.ReadInt32("CurrentArenaSeason");
            packet.ReadInt32("PreviousArenaSeason");
            packet.ReadInt32("ConquestWeeklyProgressCurrencyID");
            packet.ReadInt32("PvpSeasonID");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                packet.ReadInt32("Unknown1027_1");

            packet.ReadBit("WeeklyRewardChestsEnabled");
            packet.ReadBit("CurrentArenaSeasonUsesTeams");
            packet.ReadBit("PreviousArenaSeasonUsesTeams");
        }

        [Parser(Opcode.SMSG_RATED_PVP_INFO, ClientVersionBuild.V3_4_0_44832, ClientVersionBuild.V3_4_3_51505)]
        public static void HandleRatedBattlefieldInfo(Packet packet)
        {
            for (int i = 0; i < 6; i++)
                ReadRatedPvpBracketInfo(packet, i);
        }

        [Parser(Opcode.CMSG_BATTLEMASTER_JOIN_SKIRMISH)]
        public static void HandleBattlemasterJoinSkirmish(Packet packet)
        {
            packet.ReadPackedGuid128("BattlemasterGUID");
            packet.ReadByteE<LfgRoleFlag>("Roles");
            packet.ReadByte("Bracket");
            packet.ResetBitReader();
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                packet.ReadBit("JoinAsGroup");
            packet.ReadBit("IsRequeue");
        }

        [Parser(Opcode.SMSG_PVP_LOG_DATA)]
        public static void HandlePvPLogData(Packet packet)
        {
            var hasRatings = packet.ReadBit("HasRatings");
            var hasNames = packet.ReadBit("HasNames");
            var hasWinner = packet.ReadBit("HasWinner");

            if (hasNames)
            {
                byte[] stringLength = new byte[2];
                for (int i = 0; i < 2; i++)
                    stringLength[i] = packet.ReadByte("StringLength", i);

                for (int i = 0; i < 2; i++)
                {
                    packet.ReadPackedGuid128("PlayerGUID");
                    packet.ReadWoWString("PlayerName", stringLength[i], i);
                }
            }

            var statisticsCount = packet.ReadUInt32();

            for (int i = 0; i < 2; i++)
            {
                packet.ReadByte("PlayerCount", i);
            }

            if (hasRatings)
            {
                for (int i = 0; i < 2; i++)
                {
                    packet.ReadUInt32("TeamRating", i);
                    packet.ReadUInt32("NewTeamRating", i);
                    packet.ReadUInt32("AvgMatchmakingRating", i);
                }
            }

            if (hasWinner)
            {
                if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                    packet.ReadUInt32("Winner");
                else
                    packet.ReadByte("Winner");
            }

            for (int i = 0; i < statisticsCount; i++)
                ReadPvPMatchPlayerStatistics(packet, "Statistics", i);
        }

        public static void ReadPackedBattlegroundQueueTypeID(Packet packet, params object[] indexes)
        {
            var packedQueueId = packet.ReadUInt64();
            var battlemasterListId = packedQueueId & 0xFFFF;
            var type = (packedQueueId >> 16) & 0xF;
            var isRated = (packedQueueId >> 20) & 1;
            var teamSize = (packedQueueId >> 24) & 0x3F;
            packet.AddValue("PackedBattlegroundQueueTypeID", $"0x{packedQueueId:X} | BattlemasterListId={battlemasterListId} Type={type} ({(BattlegroundQueueIdType)type}) IsRated={isRated} TeamSize={teamSize}", indexes);
        }

        public static void ReadBattlefieldStatus_Header(Packet packet, params object[] indexes)
        {
            LfgHandler.ReadCliRideTicket(packet, indexes);

            var queueIdCount = packet.ReadUInt32();
            packet.ReadByte("RangeMin", indexes);
            packet.ReadByte("RangeMax", indexes);
            packet.ReadByte("TeamSize", indexes);
            packet.ReadInt32("InstanceID", indexes);
            for (var i = 0u; i < queueIdCount; ++i)
                ReadPackedBattlegroundQueueTypeID(packet, indexes);

            packet.ResetBitReader();
            packet.ReadBit("RegisteredMatch", indexes);
            packet.ReadBit("TournamentRules", indexes);
        }

        public static void ReadRatedMatchDeserterPenalty(Packet packet, params object[] idx)
        {
            packet.ReadInt32("PersonalRatingChange");
            packet.ReadInt32<SpellId>("QueuePenaltySpellID");
            packet.ReadInt32("QueuePenaltyDuration");
        }

        [Parser(Opcode.SMSG_AREA_SPIRIT_HEALER_TIME, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAreaSpiritHealerTime(Packet packet)
        {
            packet.ReadPackedGuid128("HealerGuid");
            packet.ReadUInt32("TimeLeft");
        }

        [Parser(Opcode.CMSG_ARENA_TEAM_ROSTER, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleArenaTeamQuery(Packet packet)
        {
            packet.ReadUInt32("TeamID");
        }

        [Parser(Opcode.SMSG_BATTLEFIELD_LIST, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlefieldList(Packet packet)
        {
            packet.ReadPackedGuid128("BattlemasterGuid");
            packet.ReadInt32("CurrentMaxInstanceIndex"); // serverside check?
            packet.ReadInt32("BattlemasterListID");
            packet.ReadByte("MinLevel");
            packet.ReadByte("MaxLevel");
            var battlefieldsCount = packet.ReadUInt32("BattlefieldsCount");
            for (var i = 0; i < battlefieldsCount; ++i)
                packet.ReadInt32("Battlefield");

            packet.ResetBitReader();
            packet.ReadBit("PvpAnywhere");
            packet.ReadBit("HasRandomWinToday");
        }

        [Parser(Opcode.SMSG_BATTLEFIELD_STATUS_ACTIVE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlefieldStatus_Active340(Packet packet)
        {
            ReadBattlefieldStatus_Header(packet);

            packet.ReadInt32<MapId>("Mapid");
            packet.ReadInt32("ShutdownTimer");
            packet.ReadInt32("StartTimer");

            packet.ResetBitReader();
            packet.ReadBit("UnkBit");
            packet.ReadBit("UnkBit_1");
            packet.ReadBit("UnkBit_2");
        }

        [Parser(Opcode.SMSG_BATTLEFIELD_STATUS_ACTIVE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlefieldStatus_Active(Packet packet)
        {
            ReadBattlefieldStatus_Header(packet);

            packet.ReadInt32<MapId>("Mapid");
            packet.ReadInt32("ShutdownTimer");
            packet.ReadInt32("StartTimer");
            packet.ReadByte("ArenaFaction");

            packet.ResetBitReader();
            packet.ReadBit("LeftEarly");
            packet.ReadBit("IsInBrawl");
        }

        [Parser(Opcode.SMSG_BATTLEFIELD_STATUS_FAILED, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleBattlefieldStatus_Failed(Packet packet)
        {
            LfgHandler.ReadCliRideTicket(packet);
            ReadPackedBattlegroundQueueTypeID(packet);
            packet.ReadInt32("Reason");
            packet.ReadPackedGuid128("ClientID");
        }

        [Parser(Opcode.SMSG_BATTLEFIELD_STATUS_NEED_CONFIRMATION, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleBattlefieldStatus_NeedConfirmation(Packet packet)
        {
            ReadBattlefieldStatus_Header(packet);
            packet.ReadInt32<MapId>("Mapid");
            packet.ReadInt32("Timeout");
            packet.ReadByte("Role");
        }

        [Parser(Opcode.SMSG_BATTLEFIELD_STATUS_NONE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleBattlefieldStatus_None(Packet packet)
        {
            LfgHandler.ReadCliRideTicket(packet);
        }

        [Parser(Opcode.SMSG_BATTLEFIELD_STATUS_QUEUED, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleBattlefieldStatus_Queued(Packet packet)
        {
            ReadBattlefieldStatus_Header(packet);
            packet.ReadInt32("AverageWaitTime");
            packet.ReadInt32("WaitTime");
            packet.ReadInt32("Unused920");

            packet.ResetBitReader();

            packet.ReadBit("AsGroup");
            packet.ReadBit("EligibleForMatchmaking");
            packet.ReadBit("SuspendedQueue");
        }

        [Parser(Opcode.SMSG_BATTLEFIELD_STATUS_GROUP_PROPOSAL_FAILED, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleBattlefieldStatus_GroupProposalFailed(Packet packet)
        {
            ReadBattlefieldStatus_Header(packet);

            // Trailing helper reads nine raw bytes (stored column-major into a
            // 3x3 grid by the client; record semantics unproven) and one
            // bit-flag byte. 3.4.0-3.4.4 (helper len 0xa7): bit byte first,
            // then nine bytes. 3.4.5+ (helper len 0xac): nine bytes first,
            // then the bit byte.
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_5_61815))
            {
                for (var i = 0; i < 9; ++i)
                    packet.ReadByte("UnkByte", i);

                packet.ResetBitReader();
                packet.ReadBit("UnkBit");
            }
            else
            {
                packet.ResetBitReader();
                packet.ReadBit("UnkBit");
                for (var i = 0; i < 9; ++i)
                    packet.ReadByte("UnkByte", i);
            }
        }

        [Parser(Opcode.SMSG_BATTLEGROUND_PLAYER_JOINED, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.SMSG_BATTLEGROUND_PLAYER_LEFT, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlegroundPlayerJoined(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
        }

        [Parser(Opcode.SMSG_BATTLEGROUND_PLAYER_POSITIONS, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlegroundPlayerPositions(Packet packet)
        {
            var battlegroundPlayerPositionCount = packet.ReadInt32("BattlegroundPlayerPositionCount");
            for (int i = 0; i < battlegroundPlayerPositionCount; i++)
            {
                packet.ReadPackedGuid128("Guid", i);
                packet.ReadVector2("Pos", i);
                packet.ReadByte("IconID", i);
                packet.ReadByte("ArenaSlot", i);
            }
        }

        [Parser(Opcode.CMSG_REQUEST_BATTLEFIELD_STATUS, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_REQUEST_RATED_PVP_INFO, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_REQUEST_PVP_REWARDS, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.SMSG_BATTLEFIELD_PORT_DENIED, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlegroundZero(Packet packet)
        {
        }

        [Parser(Opcode.SMSG_REQUEST_PVP_REWARDS_RESPONSE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleRequestPVPRewardsResponse(Packet packet)
        {
            LfgHandler.ReadLfgPlayerQuestReward(packet, "FirstRandomBGWinRewards");
            LfgHandler.ReadLfgPlayerQuestReward(packet, "FirstRandomBGLossRewards");
            LfgHandler.ReadLfgPlayerQuestReward(packet, "NthRandomBGWinRewards");
            LfgHandler.ReadLfgPlayerQuestReward(packet, "NthRandomBGLossRewards");
            LfgHandler.ReadLfgPlayerQuestReward(packet, "RatedBGRewards");
            LfgHandler.ReadLfgPlayerQuestReward(packet, "Arena2v2Rewards");
            LfgHandler.ReadLfgPlayerQuestReward(packet, "Arena3v3Rewards");
            LfgHandler.ReadLfgPlayerQuestReward(packet, "Arena5v5Rewards");
        }

        [Parser(Opcode.SMSG_PVP_MATCH_INITIALIZE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandlePvpMatchInitialize(Packet packet)
        {
            packet.ReadUInt32<MapId>("MapID");
            packet.ReadByteE<MatchState>("State");
            packet.ReadInt64("StartTime");
            packet.ReadInt64("Duration");
            packet.ReadByte("ArenaFaction");
            packet.ReadUInt32("BattlemasterListID");

            packet.ResetBitReader();
            packet.ReadBit("Registered");
            packet.ReadBit("AffectsRating");

            var hasDeserterPenalty = packet.ReadBit("HasRatedMatchDeserterPenalty");
            if (hasDeserterPenalty)
                ReadRatedMatchDeserterPenalty(packet, "RatedMatchDeserterPenalty");
        }

        [Parser(Opcode.SMSG_PVP_OPTIONS_ENABLED, ClientVersionBuild.V3_4_4_59817)]
        public static void HandlePVPOptionsEnabled(Packet packet)
        {
            packet.ReadBit("RatedBattlegrounds");
            packet.ReadBit("PugBattlegrounds");
            packet.ReadBit("WargameBattlegrounds");
            packet.ReadBit("WargameArenas");
            packet.ReadBit("RatedArenas");
            packet.ReadBit("ArenaSkirmish");
            packet.ReadBit("SoloShuffle");
            packet.ReadBit("RatedSoloShuffle");
            packet.ReadBit("BattlegroundBlitz");
            packet.ReadBit("RatedBattlegroundBlitz");
        }

        [Parser(Opcode.SMSG_RATED_PVP_INFO, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleRatedPvPInfo(Packet packet)
        {
            for (int i = 0; i < 9; i++)
                ReadRatedPvpBracketInfo344(packet, i, "Bracket");
        }

        [Parser(Opcode.SMSG_REPORT_PVP_PLAYER_AFK_RESULT, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleReportPvPPlayerAfkResult(Packet packet)
        {
            packet.ReadPackedGuid128("Offender");
            packet.ReadByteE<ReportPvPAFKResult>("Result");
            packet.ReadByte("NumBlackMarksOnOffender");
            packet.ReadByte("NumPlayersIHaveReported");
        }

        [Parser(Opcode.CMSG_AREA_SPIRIT_HEALER_QUERY, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_AREA_SPIRIT_HEALER_QUEUE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAreaSpiritHealer(Packet packet)
        {
            packet.ReadPackedGuid128("HealerGuid");
        }

        [Parser(Opcode.CMSG_BATTLEFIELD_LIST, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlefieldListClient(Packet packet)
        {
            packet.ReadInt32<BgId>("ListID");
        }

        [Parser(Opcode.CMSG_BATTLEFIELD_PORT, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlefieldPort(Packet packet)
        {
            LfgHandler.ReadCliRideTicket(packet);
            packet.ResetBitReader();
            packet.ReadBit("AcceptedInvite");
        }

        [Parser(Opcode.CMSG_BATTLEMASTER_HELLO, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlemasterHello(Packet packet)
        {
            packet.ReadPackedGuid128("GUID");
        }


        [Parser(Opcode.CMSG_BATTLEMASTER_JOIN, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlemasterJoin(Packet packet)
        {
            ReadPackedBattlegroundQueueTypeID(packet);
            packet.ReadByte("Roles");

            for (int i = 0; i < 2; i++)
                packet.ReadInt32("BlacklistMap", i);

            packet.ReadPackedGuid128("BattlemasterGuid");
            packet.ReadInt32("UnkID");
            packet.ReadInt32("BattlefieldIndexSpecific");
            packet.ReadBit("JoinAsGroup");
        }

        [Parser(Opcode.CMSG_BATTLEMASTER_JOIN_ARENA, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlemasterJoinArena(Packet packet)
        {
            packet.ReadPackedGuid128("BattlemasterGuid");
            packet.ReadByte("TeamSizeIndex");
            packet.ReadByteE<LfgRoleFlag>("Roles");
        }

        [Parser(Opcode.CMSG_REPORT_PVP_PLAYER_AFK, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleReportPvPPlayerAfk(Packet packet)
        {
            packet.ReadGuid("Offender");
        }

        [Parser(Opcode.CMSG_JOIN_RATED_BATTLEGROUND, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleJoinRatedBattleground(Packet packet)
        {
            packet.ReadByteE<LfgRoleFlag>("Roles");
        }

        [Parser(Opcode.SMSG_REQUEST_SCHEDULED_PVP_INFO_RESPONSE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleRequestScheduledPVPInfoResponse(Packet packet)
        {
            packet.ReadInt32("TimeToBrawl");
            packet.ReadInt32("BattlegroundID");
            packet.ReadInt32("LFGDungeonID");
            packet.ResetBitReader();
            packet.ReadBit("Active");
            var titleLen = packet.ReadBits(9);
            var typeLen = packet.ReadBits(10);
            var objectiveLen = packet.ReadBits(14);
            packet.ReadWoWString("Title", titleLen);
            packet.ReadWoWString("Type", typeLen);
            packet.ReadWoWString("Objective", objectiveLen);
        }

        [Parser(Opcode.CMSG_BATTLEFIELD_LEAVE, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_GET_PVP_OPTIONS_ENABLED, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_HEARTH_AND_RESURRECT, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_PVP_LOG_DATA, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleBattlegroundNull(Packet packet)
        {
        }

        [Parser(Opcode.SMSG_QUERY_ARENA_TEAM_RESPONSE)]
        public static void HandleQueryArenaTeamResponse(Packet packet)
        {
            packet.ReadUInt32("TeamID");

            packet.ResetBitReader();
            var allow = packet.ReadBit();

            if (allow)
            {
                packet.ReadUInt32("TeamID");
                packet.ReadUInt32("TeamSize");
                packet.ReadUInt32("EmblemBackground");
                packet.ReadUInt32("EmblemIconStyle");
                packet.ReadUInt32("EmblemIconColor");
                packet.ReadUInt32("EmblemBorderStyle");
                packet.ReadUInt32("EmblemBorderColor");

                packet.ResetBitReader();
                var nameLength = packet.ReadBits(7);
                packet.ReadWoWString("Name", nameLength);
            }
        }

        private static void ReadClientOpponentSpecDataLegacy(Packet packet, int index)
        {
            packet.ReadUInt32("SpecializationID", index);
            packet.ReadUInt32("UnkUInt32", index);
            packet.ReadPackedGuid128("Guid", index);
        }

        [Parser(Opcode.SMSG_ARENA_PREP_OPPONENT_SPECIALIZATIONS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_3_51666)]
        public static void HandleArenaPrepOpponentSpecializationsLegacy(Packet packet)
        {
            var count = packet.ReadUInt32("OpponentDataCount");
            for (var i = 0u; i < count; ++i)
                ReadClientOpponentSpecDataLegacy(packet, (int)i);
        }

        private static void ReadClientOpponentSpecData(Packet packet, int index)
        {
            packet.ReadUInt32("SpecializationID", index);
            packet.ReadByte("Unk", index);
            packet.ReadPackedGuid128("Guid", index);
        }

        [Parser(Opcode.SMSG_ARENA_PREP_OPPONENT_SPECIALIZATIONS, ClientBranch.WotLK, ClientVersionBuild.V3_4_3_51666)]
        public static void HandleArenaPrepOpponentSpecializations(Packet packet)
        {
            var count = packet.ReadUInt32("OpponentDataCount");
            for (var i = 0u; i < count; ++i)
                ReadClientOpponentSpecData(packet, (int)i);
        }

        [Parser(Opcode.SMSG_COMMENTATOR_STATE_CHANGED, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleCommentatorStateChanged(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_BATTLEGROUND_INFO_THROTTLED, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleBattlegroundInfoThrottled(Packet packet)
        {
            packet.ReadToEnd();
        }

        [Parser(Opcode.SMSG_ARENA_CROWD_CONTROL_SPELL_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleArenaCrowdControlSpellResult(Packet packet)
        {
            packet.ReadPackedGuid128("PlayerGuid");
            packet.ReadUInt32("SpellID");
            packet.ReadUInt32("ItemID");
        }

        [Parser(Opcode.SMSG_BATTLEGROUND_POINTS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleBattlegroundPoints(Packet packet)
        {
            packet.ReadInt16("Points");
            packet.ReadBit("Team");
        }

        [Parser(Opcode.SMSG_CHECK_WARGAME_ENTRY, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleCheckWargameEntry(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadUInt64("UnkUInt64_1");
            packet.ReadUInt64("UnkUInt64_2");
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_WARGAME_REQUEST_SUCCESSFULLY_SENT_TO_OPPONENT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleWargameRequestSuccessfullySentToOpponent(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
        }

        public static void ReadBattlegroundCapturePointInfo(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadVector2("Pos", idx);
            var state = packet.ReadByte("State", idx);
            if (state == 2 || state == 3)
            {
                packet.ReadTime64("CaptureTime", idx);
                packet.ReadUInt32("CaptureTotalDuration", idx);
            }
        }

        [Parser(Opcode.SMSG_MAP_OBJECTIVES_INIT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleMapObjectivesInit(Packet packet)
        {
            var count = packet.ReadUInt32("CapturePointInfoCount");
            for (var i = 0u; i < count; ++i)
                ReadBattlegroundCapturePointInfo(packet, "CapturePointInfo", i);
        }

        [Parser(Opcode.SMSG_PLAYER_BATTLEFIELD_AUTO_QUEUE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandlePlayerBattlefieldAutoQueue(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32");
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_ARENA_TEAM_COMMAND_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleArenaTeamCommandResult(Packet packet)
        {
            packet.ReadByte("Action");
            packet.ReadByte("ErrorId");
            var teamNameLength = packet.ReadBits("TeamNameLength", 7);
            var playerNameLength = packet.ReadBits("PlayerNameLength", 6);
            packet.ReadWoWString("TeamName", teamNameLength);
            packet.ReadWoWString("PlayerName", playerNameLength);
        }

        [Parser(Opcode.SMSG_ARENA_TEAM_INVITE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleArenaTeamInvite(Packet packet)
        {
            packet.ReadPackedGuid128("Guid_1");
            packet.ReadUInt32("UnkUInt32");
            packet.ReadPackedGuid128("Guid_2");
            var stringLength1 = packet.ReadBits("StringLength_1", 6);
            var stringLength2 = packet.ReadBits("StringLength_2", 7);
            packet.ReadWoWString("String_1", stringLength1);
            packet.ReadWoWString("String_2", stringLength2);
        }

        [Parser(Opcode.SMSG_ARENA_TEAM_STATS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleArenaTeamStatsRaw(Packet packet)
        {
            packet.ReadToEnd();
        }

        [Parser(Opcode.SMSG_BATTLEGROUND_INIT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleBattlegroundInitRaw(Packet packet)
        {
            packet.ReadToEnd();
        }

        private static void ReadBattlefieldStatusHeader(Packet packet, params object[] indexes)
        {
            LfgHandler.ReadCliRideTicket(packet, indexes);
            var queueIdCount = packet.ReadUInt32("QueueIdCount", indexes);
            packet.ReadByte("RangeMin", indexes);
            packet.ReadByte("RangeMax", indexes);
            packet.ReadByte("TeamSize", indexes);
            packet.ReadUInt32("InstanceID", indexes);
            for (var i = 0u; i < queueIdCount; ++i)
                packet.ReadUInt64("UnkUInt64", indexes, i);
            packet.ResetBitReader();
            packet.ReadBit("RegisteredMatch", indexes);
            packet.ReadBit("TournamentRules", indexes);
        }

        [Parser(Opcode.SMSG_BATTLEFIELD_STATUS_WAIT_FOR_GROUPS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleBattlefieldStatusWaitForGroups(Packet packet)
        {
            ReadBattlefieldStatusHeader(packet, "Hdr");
            packet.ReadUInt32<MapId>("Mapid");
            packet.ReadUInt32("Timeout");
            for (var i = 0; i < 2; ++i)
            {
                packet.ReadByte("TotalPlayers", i);
                packet.ReadByte("AwaitingPlayers", i);
            }

            // Trailing helper: nine raw bytes + one bit-flag byte. 3.4.0-3.4.4
            // (helper len 0xa7): bit byte first. 3.4.5+ (helper len 0xac):
            // bit byte last.
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_5_61815))
            {
                for (var i = 0; i < 3; ++i)
                {
                    packet.ReadByte("UnkByte_1", i);
                    packet.ReadByte("UnkByte_2", i);
                    packet.ReadByte("UnkByte_3", i);
                }

                packet.ResetBitReader();
                packet.ReadBit("UnkBool");
            }
            else
            {
                packet.ResetBitReader();
                packet.ReadBit("UnkBool");
                for (var i = 0; i < 3; ++i)
                {
                    packet.ReadByte("UnkByte_1", i);
                    packet.ReadByte("UnkByte_2", i);
                    packet.ReadByte("UnkByte_3", i);
                }
            }
        }

        [Parser(Opcode.SMSG_ARENA_TEAM_ROSTER, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleArenaTeamRoster(Packet packet)
        {
            packet.ReadUInt32("TeamID");
            packet.ReadUInt32("TeamSize");
            packet.ReadUInt32("MatchesPlayed");
            packet.ReadUInt32("MatchesWon");
            packet.ReadUInt32("SeasonMatchesPlayed");
            packet.ReadUInt32("SeasonMatchesWon");
            packet.ReadUInt32("Rating");
            packet.ReadUInt32("Ranking");
            var membersCount = packet.ReadUInt32("MembersCount");
            packet.ResetBitReader();
            packet.ReadBit("Disqualified");
            for (var i = 0u; i < membersCount; ++i)
            {
                packet.ReadPackedGuid128("MemberGUID", i);
                packet.ReadByte("Online", i);
                packet.ReadUInt32("Rank", i);
                packet.ReadByte("Level", i);
                packet.ReadByteE<Class>("Class", i);
                packet.ReadUInt32("WeekMatches", i);
                packet.ReadUInt32("WeekWins", i);
                packet.ReadUInt32("SeasonMatches", i);
                packet.ReadUInt32("SeasonWins", i);
                packet.ReadUInt32("ContributionRating", i);
                packet.ResetBitReader();
                var nameLength = packet.ReadBits("NameLength", 6, i);
                var hasGDFRating = packet.ReadBit("HasGDFRating", i);
                var hasGDVariance = packet.ReadBit("HasGDVariance", i);
                packet.ReadWoWString("Name", nameLength, i);
                if (hasGDFRating)
                    packet.ReadSingle("GDFRating", i);
                if (hasGDVariance)
                    packet.ReadSingle("GDFVariance", i);
            }
        }

        [Parser(Opcode.SMSG_ARENA_TEAM_EVENT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleArenaTeamEventLegacy(Packet packet)
        {
            packet.ReadByte("UnkByte");
            var stringLength1 = packet.ReadBits("StringLength_1", 9);
            var stringLength2 = packet.ReadBits("StringLength_2", 9);
            var stringLength3 = packet.ReadBits("StringLength_3", 9);
            packet.ReadWoWString("String_1", stringLength1);
            packet.ReadWoWString("String_2", stringLength2);
            packet.ReadWoWString("String_3", stringLength3);
        }

        [Parser(Opcode.SMSG_ARENA_TEAM_EVENT, ClientBranch.WotLK, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleArenaTeamEvent(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32");
            var stringLength1 = packet.ReadBits("StringLength_1", 9);
            var stringLength2 = packet.ReadBits("StringLength_2", 9);
            var stringLength3 = packet.ReadBits("StringLength_3", 9);
            packet.ReadWoWString("String_1", stringLength1);
            packet.ReadWoWString("String_2", stringLength2);
            packet.ReadWoWString("String_3", stringLength3);
        }

        private static void ReadCommentatorMapNested(Packet packet, params object[] idx)
        {
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt16("UnkUInt16", idx);
            packet.ReadByte("UnkByte", idx);
        }

        [Parser(Opcode.SMSG_COMMENTATOR_MAP_INFO, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleCommentatorMapInfo(Packet packet)
        {
            packet.ReadUInt64("UnkUInt64");
            var mapCount = packet.ReadUInt32("MapCount");
            for (var m = 0u; m < mapCount; ++m)
            {
                packet.ReadUInt32("UnkUInt32_1", m);
                packet.ReadUInt32("UnkUInt32_2", m);
                packet.ReadUInt32("UnkUInt32_3", m);
                packet.ReadUInt32("UnkUInt32_4", m);
                var entryCount = packet.ReadUInt32("EntryCount", m);
                for (var i = 0u; i < entryCount; ++i)
                {
                    packet.ReadUInt32("EntryUnkUInt32_1", m, i);
                    ReadCommentatorMapNested(packet, m, i);
                    packet.ReadUInt64("EntryUnkUInt64", m, i);
                    packet.ReadUInt32("EntryUnkUInt32_2", m, i);
                    for (var g = 0; g < 2; ++g)
                    {
                        packet.ReadPackedGuid128("Guid", m, i, g);
                        var itemCount = packet.ReadUInt32("ItemCount", m, i, g);
                        for (var j = 0u; j < itemCount; ++j)
                        {
                            packet.ReadPackedGuid128("ItemGuid", m, i, g, j);
                            ReadCommentatorMapNested(packet, m, i, g, j);
                        }
                    }
                }
            }
        }

        private static void ReadCommentatorPlayerNestedB(Packet packet, params object[] idx)
        {
            packet.ReadUInt32("Unk0", idx);
            packet.ReadUInt32("Unk1", idx);
            packet.ReadSingle("Unk2", idx);
            packet.ReadByte("Unk3", idx);
        }

        private static void ReadCommentatorPlayerNestedC(Packet packet, params object[] idx)
        {
            packet.ReadUInt32("Unk0", idx);
            packet.ReadUInt32("Unk1", idx);
        }

        private static void ReadCommentatorPlayerNestedA(Packet packet, params object[] idx)
        {
            for (var i = 0; i < 5; ++i)
                packet.ReadUInt32("Unk", idx, i);
            packet.ReadSingle("UnkFloat", idx);
            var flags = packet.ReadByte("Flags", idx);
            var flag0 = (flags & 0x80) != 0;
            var flag1 = (flags & 0x40) != 0;
            if (flag0)
                packet.ReadUInt32("UnkFlag0", idx);
            if (flag1)
                packet.ReadUInt32("UnkFlag1", idx);
        }

        [Parser(Opcode.SMSG_COMMENTATOR_PLAYER_INFO, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleCommentatorPlayerInfo(Packet packet)
        {
            packet.ReadUInt32("MapID");
            packet.ReadUInt32("InstanceKey0");
            packet.ReadUInt16("InstanceKey1");
            packet.ReadByte("InstanceKey2");
            packet.ReadUInt64("InstanceKey3");
            var playerCount = packet.ReadUInt32("PlayerCount");
            packet.ReadByte("UnkByteFlag");
            var modern = ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817);

            for (var i = 0u; i < playerCount; ++i)
            {
                packet.ReadPackedGuid128("Guid", i);
                packet.ReadByte("UnkByte0", i);
                if (modern)
                {
                    packet.ReadByte("UnkByte1", i);
                    packet.ReadByte("UnkByte2", i);
                }
                else
                    packet.ReadUInt32("UnkUInt32_0", i);
                packet.ReadUInt16("UnkUInt16_0", i);
                packet.ReadUInt16("UnkUInt16_1", i);
                for (var j = 0; j < 4; ++j)
                    packet.ReadUInt32("UnkUInt32", i, j);
                packet.ReadByte("UnkByte3", i);
                packet.ReadByte("UnkByte4", i);

                var countA = packet.ReadUInt32("VecACount", i);
                var countB = packet.ReadUInt32("VecBCount", i);
                var countC = packet.ReadUInt32("VecCCount", i);

                for (var j = 0u; j < countB; ++j)
                    ReadCommentatorPlayerNestedB(packet, i, j);
                for (var j = 0u; j < countC; ++j)
                    ReadCommentatorPlayerNestedC(packet, i, j);
                for (var j = 0u; j < countA; ++j)
                    ReadCommentatorPlayerNestedA(packet, i, j);
            }
        }

        private static void ReadQueueSummaryTag0(Packet packet, params object[] idx)
        {
            var count1 = packet.ReadUInt32("List1Count", idx);
            var count2 = packet.ReadUInt32("List2Count", idx);
            var count3 = packet.ReadUInt32("List3Count", idx);
            for (var i = 0u; i < count1; ++i)
                packet.ReadUInt32("List1Value", idx, i);
            for (var i = 0u; i < count2; ++i)
                packet.ReadUInt32("List2Value", idx, i);
            for (var i = 0u; i < count3; ++i)
                packet.ReadByte("List3Value", idx, i);
            packet.ReadByte("Flags", idx);
        }

        private static void ReadQueueSummaryTag2(Packet packet, params object[] idx)
        {
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadUInt32("UnkUInt32_3", idx);
            packet.ReadByte("UnkByte", idx);
            packet.ReadUInt32("UnkUInt32_4", idx);
            packet.ReadByte("Flags", idx);
        }

        public static void ReadQueueSummaryNestedStandard(Packet packet, params object[] idx)
        {
            var count = packet.ReadUInt32("Count", idx);
            packet.ReadSingle("UnkFloat", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            for (var i = 0u; i < count; ++i)
                packet.ReadUInt32("Value", idx, i);

            packet.ResetBitReader();
            var length1 = packet.ReadBits("Length1", 10, idx);
            var length2 = packet.ReadBits("Length2", 11, idx);
            var length3 = packet.ReadBits("Length3", 8, idx);
            var flags = new bool[7];
            for (var i = 0; i < flags.Length; ++i)
                flags[i] = packet.ReadBit("Flag", idx, i);
            packet.ResetBitReader();

            packet.ReadWoWString("String1", (int)length1, idx);
            packet.ReadWoWString("String2", (int)length2, idx);
            packet.ReadWoWString("String3", (int)length3, idx);
            if (flags[4])
                packet.ReadUInt32("UnkUInt32Flagged", idx);
        }

        private static void ReadQueueSummaryVector4Legacy(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadByte("UnkByte_1", idx);
            packet.ReadByte("UnkByte_2", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadByte("UnkByte_3", idx);
            packet.ReadByte("Flags", idx);
        }

        private static void ReadQueueSummaryVector4(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadByte("UnkByte_1", idx);
            packet.ReadByte("UnkByte_2", idx);
            packet.ReadByte("UnkByte_3", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadByte("UnkByte_4", idx);
            packet.ReadByte("Flags", idx);
        }

        private static void ReadQueueSummaryTag1CommonLists(Packet packet, uint count1, uint count2, uint count3)
        {
            for (var i = 0u; i < count1; ++i)
                packet.ReadPackedGuid128("Guid1", i);
            for (var i = 0u; i < count2; ++i)
                packet.ReadPackedGuid128("Guid2", i);
            for (var i = 0u; i < count3; ++i)
                packet.ReadPackedGuid128("Guid3", i);
        }

        public static void ReadQueueSummaryTag1Legacy(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadUInt64("UnkUInt64", idx);
            packet.ReadByte("UnkFlagByte1", idx);
            packet.ReadUInt32("UnkUInt32_3", idx);
            for (var i = 0; i < 5; ++i)
                packet.ReadPackedGuid128("GuidList", idx, i);
            for (var i = 0; i < 3; ++i)
                packet.ReadUInt32("UnkUInt32List", idx, i);
            var count1 = packet.ReadUInt32("Count1", idx);
            var count2 = packet.ReadUInt32("Count2", idx);
            var count3 = packet.ReadUInt32("Count3", idx);
            var count4 = packet.ReadUInt32("Count4", idx);
            packet.ReadUInt32("UnkUInt32_4", idx);
            packet.ReadUInt64("UnkUInt64_2", idx);
            packet.ReadByte("UnkByte", idx);
            packet.ReadPackedGuid128("Guid2", idx);
            ReadQueueSummaryTag1CommonLists(packet, count1, count2, count3);
            ReadQueueSummaryNestedStandard(packet, idx);
            packet.ReadByte("UnkFlagByte2", idx);
            for (var i = 0u; i < count4; ++i)
                ReadQueueSummaryVector4Legacy(packet, idx, i);
        }

        public static void ReadQueueSummaryTag1_342(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadUInt64("UnkUInt64", idx);
            packet.ReadByte("UnkFlagByte1", idx);
            packet.ReadUInt32("UnkUInt32_3", idx);
            packet.ReadByte("UnkByte_1", idx);
            for (var i = 0; i < 5; ++i)
                packet.ReadPackedGuid128("GuidList", idx, i);
            for (var i = 0; i < 3; ++i)
                packet.ReadUInt32("UnkUInt32List", idx, i);
            var count1 = packet.ReadUInt32("Count1", idx);
            var count2 = packet.ReadUInt32("Count2", idx);
            var count3 = packet.ReadUInt32("Count3", idx);
            var count4 = packet.ReadUInt32("Count4", idx);
            packet.ReadUInt32("UnkUInt32_4", idx);
            packet.ReadUInt64("UnkUInt64_2", idx);
            packet.ReadByte("UnkByte_2", idx);
            packet.ReadPackedGuid128("Guid2", idx);
            ReadQueueSummaryTag1CommonLists(packet, count1, count2, count3);
            ReadQueueSummaryNestedStandard(packet, idx);
            packet.ReadByte("UnkFlagByte2", idx);
            for (var i = 0u; i < count4; ++i)
                ReadQueueSummaryVector4(packet, idx, i);
        }

        public static void ReadQueueSummaryNested343(Packet packet, params object[] idx)
        {
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadSingle("UnkFloat", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            var high = packet.ReadByte("Length1High", idx);
            packet.ResetBitReader();
            var length1 = ((uint)high << 2) | packet.ReadBits("Length1Low", 2, idx);
            var length2 = packet.ReadBits("Length2", 11, idx);
            var length3 = packet.ReadBits("Length3", 8, idx);
            var flags = new bool[10];
            for (var i = 0; i < flags.Length; ++i)
                flags[i] = packet.ReadBit("Flag", idx, i);
            if (flags[8])
                packet.ReadBit("ExtraBit", idx);
            packet.ResetBitReader();

            packet.ReadWoWString("String1", (int)length1, idx);
            packet.ReadWoWString("String2", (int)length2, idx);
            packet.ReadWoWString("String3", (int)length3, idx);
            if (flags[4])
                packet.ReadUInt32("UnkUInt32Flag1", idx);
            if (flags[5])
                packet.ReadUInt32("UnkUInt32Flag2", idx);
            if (flags[6])
                packet.ReadUInt32("UnkUInt32Flag3", idx);
            if (flags[7])
                packet.ReadByte("UnkByteFlag1", idx);
            if (flags[9])
                packet.ReadByte("UnkByteFlag2", idx);
        }

        private static void ReadQueueSummaryFloatList343(Packet packet, params object[] idx)
        {
            packet.ReadSingle("UnkFloat_1", idx);
            packet.ReadSingle("UnkFloat_2", idx);
            var count = packet.ReadUInt32("Count", idx);
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadUInt32("UnkUInt32_1", idx, i);
                packet.ReadSingle("UnkFloat", idx, i);
                packet.ReadUInt32("UnkUInt32_2", idx, i);
                packet.ReadUInt32("UnkUInt32_3", idx, i);
                packet.ReadByte("Flags", idx, i);
            }
        }

        public static void ReadQueueSummaryTag1_343(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadUInt64("UnkUInt64", idx);
            packet.ReadByte("UnkFlagByte1", idx);
            packet.ReadUInt32("UnkUInt32_3", idx);
            packet.ReadByte("UnkByte_1", idx);
            for (var i = 0; i < 5; ++i)
                packet.ReadPackedGuid128("GuidList", idx, i);
            for (var i = 0; i < 3; ++i)
                packet.ReadUInt32("UnkUInt32List", idx, i);
            var count1 = packet.ReadUInt32("Count1", idx);
            var count2 = packet.ReadUInt32("Count2", idx);
            var count3 = packet.ReadUInt32("Count3", idx);
            var count4 = packet.ReadUInt32("Count4", idx);
            packet.ReadUInt32("UnkUInt32_4", idx);
            packet.ReadUInt64("UnkUInt64_2", idx);
            packet.ReadByte("UnkByte_2", idx);
            packet.ReadPackedGuid128("Guid2", idx);
            for (var i = 0; i < 7; ++i)
            {
                packet.ReadUInt32("FixedPairValue", idx, i);
                packet.ReadByte("FixedPairByte", idx, i);
            }
            packet.ReadUInt32("UnkUInt32_5", idx);
            ReadQueueSummaryTag1CommonLists(packet, count1, count2, count3);
            ReadQueueSummaryNested343(packet, idx);
            packet.ReadByte("UnkFlagByte2", idx);
            ReadQueueSummaryFloatList343(packet, idx);
            for (var i = 0u; i < count4; ++i)
                ReadQueueSummaryVector4(packet, idx, i);
        }

        private static void ReadQueueSummaryNestedList344(Packet packet, params object[] idx)
        {
            packet.ReadSingle("UnkFloat_1", idx);
            packet.ReadSingle("UnkFloat_2", idx);
            var count = packet.ReadUInt32("Count", idx);
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadUInt32("UnkUInt32_1", idx, i);
                packet.ReadSingle("UnkFloat", idx, i);
                packet.ReadUInt32("UnkUInt32_2", idx, i);
                packet.ReadUInt32("UnkUInt32_3", idx, i);
                packet.ReadByte("UnkByte", idx, i);
                packet.ReadByte("Flags", idx, i);
            }
        }

        public static void ReadQueueSummaryNested344(Packet packet, params object[] idx)
        {
            packet.ResetBitReader();
            var count = packet.ReadBits("Count", 5, idx);
            var length1 = packet.ReadBits("Length1", 10, idx);
            var length2 = packet.ReadBits("Length2", 11, idx);
            var length3 = packet.ReadBits("Length3", 8, idx);
            var flags = new bool[9];
            for (var i = 0; i < flags.Length; ++i)
                flags[i] = packet.ReadBit("Flag", idx, i);
            packet.ResetBitReader();

            ReadQueueSummaryNestedList344(packet, idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadSingle("UnkFloat", idx);
            for (var i = 0u; i < count; ++i)
                packet.ReadUInt32("Value", idx, i);
            packet.ReadWoWString("String1", (int)length1, idx);
            packet.ReadWoWString("String2", (int)length2, idx);
            packet.ReadWoWString("String3", (int)length3, idx);
            if (flags[4])
                packet.ReadUInt32("UnkUInt32Flag1", idx);
            if (flags[5])
                packet.ReadUInt32("UnkUInt32Flag2", idx);
            if (flags[6])
                packet.ReadUInt32("UnkUInt32Flag3", idx);
            if (flags[7])
                packet.ReadByte("UnkByteFlag", idx);
        }

        public static void ReadQueueSummaryTag1_344(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadUInt64("UnkUInt64", idx);
            packet.ReadByte("UnkFlagByte1", idx);
            packet.ReadUInt32("UnkUInt32_3", idx);
            packet.ReadByte("UnkByte_1", idx);
            for (var i = 0; i < 5; ++i)
                packet.ReadPackedGuid128("GuidList", idx, i);
            for (var i = 0; i < 3; ++i)
                packet.ReadUInt32("UnkUInt32List", idx, i);
            var count1 = packet.ReadUInt32("Count1", idx);
            var count2 = packet.ReadUInt32("Count2", idx);
            var count3 = packet.ReadUInt32("Count3", idx);
            var count4 = packet.ReadUInt32("Count4", idx);
            packet.ReadUInt32("UnkUInt32_4", idx);
            packet.ReadUInt64("UnkUInt64_2", idx);
            packet.ReadByte("UnkByte_2", idx);
            packet.ReadPackedGuid128("Guid2", idx);
            for (var i = 0; i < 9; ++i)
            {
                packet.ReadUInt32("FixedPairValue", idx, i);
                packet.ReadByte("FixedPairByte", idx, i);
            }
            packet.ReadByte("UnkByte_3", idx);
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_5_61815))
                packet.ReadByte("UnkByte_4", idx);
            ReadQueueSummaryTag1CommonLists(packet, count1, count2, count3);
            ReadQueueSummaryNested344(packet, idx);
            packet.ReadByte("UnkFlagByte2", idx);
            ReadQueueSummaryNestedList344(packet, idx);
            for (var i = 0u; i < count4; ++i)
                ReadQueueSummaryVector4(packet, idx, i);
        }

        private static void ReadQueueSummaryEntry(Packet packet, bool legacy, bool v342, bool v343, params object[] idx)
        {
            var tag = packet.ReadByte("Tag", idx);
            var type = (tag >> 5) & 3;
            switch (type)
            {
                case 0:
                    ReadQueueSummaryTag0(packet, idx);
                    break;
                case 1:
                    if (legacy)
                        ReadQueueSummaryTag1Legacy(packet, idx);
                    else if (v342)
                        ReadQueueSummaryTag1_342(packet, idx);
                    else if (v343)
                        ReadQueueSummaryTag1_343(packet, idx);
                    else
                        ReadQueueSummaryTag1_344(packet, idx);
                    break;
                case 2:
                    ReadQueueSummaryTag2(packet, idx);
                    break;
            }
        }

        [Parser(Opcode.SMSG_QUEUE_SUMMARY_UPDATE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleQueueSummaryUpdate(Packet packet)
        {
            var legacy = !ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_2_50063);
            var v342 = !legacy && !ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_3_51666);
            var v343 = !legacy && !v342 && !ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817);

            packet.ReadUInt64("UnkUInt64_1");
            packet.ReadUInt64("UnkUInt64_2");
            packet.ReadPackedGuid128("Guid_1");
            packet.ReadPackedGuid128("Guid_2");
            packet.ReadPackedGuid128("Guid_3");
            if (legacy)
            {
                var entryCount = packet.ReadUInt32("EntryCount");
                packet.ReadByte("Flags");
                for (var i = 0u; i < entryCount; ++i)
                    ReadQueueSummaryEntry(packet, true, false, false, i);
                return;
            }

            if (v342 || v343)
                packet.ReadUInt32("UnkUInt32");
            else
                packet.ReadByte("UnkByte");

            var count = packet.ReadUInt32("EntryCount");
            packet.ReadByte("Flags");
            for (var i = 0u; i < count; ++i)
                ReadQueueSummaryEntry(packet, false, v342, v343, i);
        }

        [Parser(Opcode.SMSG_PVP_MATCH_START, ClientVersionBuild.V3_4_4_59817)]
        public static void HandlePvpMatchStart(Packet packet)
        {
            // 3.4.4/3.4.5 only (0x420031). Decoded from the shipped 3.4.4.59817
            // client (binary-verified dispatch):
            // case [addr] (59817) / [addr] (61815) / [addr] (63697),
            // all len 0x35a; element reader [addr] (59817) / [addr]
            // (61815), both len 0x4dd / 31 reads (3.4.4 = 3.4.5 proven).
            //
            // The 3.4.2 (0x2952, element [addr] len 0x657 / 41 reads) and
            // 3.4.3 (0x2953, element [addr] len 0x4fd / 30 reads) variants
            // are structurally different (deeper element + different sub-readers)
            // and are deliberately NOT registered here pending their own
            // transcription - see the pvp-match-start structure doc. No WPP
            // handler existed for this opcode before; TC master has the name only
            // (no struct). Field roles beyond widths are unproven; no .pkt capture
            // exists, so this is validated by deterministic round-trip tests only.
            //
            // Top level: U32, U32, U8, U8 (bit7 -> a client-internal record field),
            // U32 playerCount, U64, then playerCount x element (each 0x168 bytes).
            packet.ReadUInt32("UnkUInt32");
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadByte("UnkByte");
            packet.ReadByte("UnkByte_1");
            uint playerCount = packet.ReadUInt32("PlayerCount");
            packet.ReadUInt64("UnkUInt64");

            for (uint i = 0; i < playerCount; i++)
                ReadPvpMatchStartPlayer(packet, i);
        }

        // Element reader [addr] (3.4.4) / [addr] (3.4.5), len 0x4dd.
        // Wire order (counts first, then the fill loops, interleaved as in the
        // disassembly): PG, U8, five U32 (three vector counts + two direct),
        // two U32 counts, then the loops; the trailing gated blocks are driven by
        // the second U8's bit7/bit6 (helpers [addr]/[addr] set the
        // record gates dest+0xf0/dest+0x148 to those bits deterministically).
        public static void ReadPvpMatchStartPlayer(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("PlayerGuid", idx);
            packet.ReadByte("Flags", idx);

            uint array1Count = packet.ReadUInt32("Array1Count", idx);
            uint array2Count = packet.ReadUInt32("Array2Count", idx);
            uint array3Count = packet.ReadUInt32("Array3Count", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadUInt32("UnkUInt32_3", idx);
            packet.ReadUInt32("UnkUInt32_4", idx);
            uint array4Count = packet.ReadUInt32("Array4Count", idx);
            uint array5Count = packet.ReadUInt32("Array5Count", idx);

            for (uint j = 0; j < array4Count; j++)
                packet.ReadUInt32("Array4", j, idx);
            for (uint j = 0; j < array5Count; j++)
                packet.ReadUInt32("Array5", j, idx);

            uint treeCount = packet.ReadUInt32("TreeCount", idx);
            uint array6Count = packet.ReadUInt32("Array6Count", idx);

            for (uint j = 0; j < array1Count; j++)
                packet.ReadUInt32("Array1", j, idx);
            for (uint j = 0; j < array2Count; j++)
                packet.ReadUInt32("Array2", j, idx);
            for (uint j = 0; j < array3Count; j++)
            {
                packet.ReadPackedGuid128("Array3Guid", j, idx);
                packet.ReadUInt32("Array3Field1", j, idx);
                packet.ReadUInt32("Array3Field2", j, idx);
            }
            for (uint j = 0; j < array6Count; j++)
                packet.ReadUInt32("Array6", j, idx);
            for (uint j = 0; j < treeCount; j++)
                ReadPvpMatchStartTreeNode(packet, j, idx);

            byte flags2 = packet.ReadByte("Flags2", idx);
            if ((flags2 & 0x80) != 0)
            {
                // gate1 = flags2 bit7
                uint tailArray1Count = packet.ReadUInt32("TailArray1Count", idx);
                uint tailArray2Count = packet.ReadUInt32("TailArray2Count", idx);
                for (uint j = 0; j < tailArray1Count; j++)
                {
                    packet.ReadUInt32("TailArray1Field1", j, idx);
                    packet.ReadUInt16("TailArray1Field2", j, idx);
                    packet.ReadByte("TailArray1Field3", j, idx);
                }
                for (uint j = 0; j < tailArray2Count; j++)
                {
                    packet.ReadUInt32("TailArray2Field1", j, idx);
                    packet.ReadByte("TailArray2Field2", j, idx);
                    packet.ReadByte("TailArray2Field3", j, idx);
                }
            }
            if ((flags2 & 0x40) != 0)
            {
                // gate2 = flags2 bit6; sub-reader [addr] (len 0x1c0).
                packet.ReadUInt32("TailStructField1", idx);
                packet.ReadUInt32("TailStructField2", idx);
                uint g1 = packet.ReadUInt32("TailStructArray1Count", idx);
                uint g2 = packet.ReadUInt32("TailStructArray2Count", idx);
                uint g3 = packet.ReadUInt32("TailStructArray3Count", idx);
                for (uint j = 0; j < g1; j++)
                    packet.ReadUInt32("TailStructArray1", j, idx);
                for (uint j = 0; j < g2; j++)
                {
                    packet.ReadUInt32("TailStructArray2Field1", j, idx);
                    packet.ReadUInt32("TailStructArray2Field2", j, idx);
                }
                for (uint j = 0; j < g3; j++)
                {
                    packet.ReadUInt32("TailStructArray3Field1", j, idx);
                    packet.ReadUInt32("TailStructArray3Field2", j, idx);
                    packet.ReadUInt32("TailStructArray3Field3", j, idx);
                }
            }
        }

        // Recursive tree node (vec@0xa8 element reader [addr], len 0x163;
        // identical len in all three version variants). The flag threaded by the
        // element reader does not gate any read, so the wire is flag-independent.
        public static void ReadPvpMatchStartTreeNode(Packet packet, params object[] idx)
        {
            packet.ReadUInt32("Field1", idx);
            packet.ReadUInt32("Field2", idx);
            uint array1Count = packet.ReadUInt32("Array1Count", idx);
            uint array2Count = packet.ReadUInt32("Array2Count", idx);
            uint childCount = packet.ReadUInt32("ChildCount", idx);
            for (uint j = 0; j < array1Count; j++)
                packet.ReadUInt32("Array1", j, idx);
            for (uint j = 0; j < array2Count; j++)
                packet.ReadUInt32("Array2", j, idx);
            for (uint j = 0; j < childCount; j++)
                ReadPvpMatchStartTreeNode(packet, j, idx);
        }

        // SMSG_PVP_MATCH_START 3.4.0b/3.4.1/3.4.2 variant (opcode 0x2952). The
        // top-level header is three U32 then a U8 (bit7 -> a client-internal
        // field), then U32 count + U64 - this differs from 3.4.3/3.4.4/3.4.5
        // (two U32 + two U8). The element reader is shared with 3.4.3
        // (vec@0x48 = PG + U32, seven vectors incl. c150/vec@0x150).
        //
        // Proven binary state equality (shipped clients, dispatch verified per
        // build): 3.4.2.50063 case [addr] / element [addr] (len
        // 0x657); 3.4.0.45854 case [addr] / driver [addr] / element
        // [addr] (len 0x657) - the 3.4.0b/3.4.1 element structure is
        // NORMALIZED-IDENTICAL to the 3.4.2 element (111/111 tokens: same
        // primitives, helper lengths, record offsets), and the 3.4.1 upper
        // bound 49936 element matches 45854. So one handler serves the whole
        // [45854, 51505) range. Field roles beyond widths are unproven; no
        // .pkt capture exists, so this is validated by deterministic round-trip
        // tests only.
        [Parser(Opcode.SMSG_PVP_MATCH_START, ClientVersionBuild.V3_4_0_45854, ClientVersionBuild.V3_4_3_51505)]
        public static void HandlePvpMatchStart342(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32");
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadByte("UnkByte"); // bit7 -> client-internal record field
            uint playerCount = packet.ReadUInt32("PlayerCount");
            packet.ReadUInt64("UnkUInt64");

            for (uint i = 0; i < playerCount; i++)
                ReadPvpMatchStartPlayerV342(packet, i);
        }

        // SMSG_PVP_MATCH_START 3.4.3 variant (top-level case [addr] on
        // 3.4.3.51666, binary-verified dispatch; opcode 0x2953). The 3.4.3
        // top-level header matches 3.4.4/3.4.5 (two U32 + two U8), but the
        // element reader differs: vec@0x48 = PG + U32 (3.4.4/3.4.5 use
        // PG + U32 + U32). The element reader is shared with 3.4.2.
        [Parser(Opcode.SMSG_PVP_MATCH_START, ClientVersionBuild.V3_4_3_51505, ClientVersionBuild.V3_4_4_59817)]
        public static void HandlePvpMatchStart343(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32");
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadByte("UnkByte");
            packet.ReadByte("UnkByte_1"); // bit7 -> client-internal record field
            uint playerCount = packet.ReadUInt32("PlayerCount");
            packet.ReadUInt64("UnkUInt64");

            for (uint i = 0; i < playerCount; i++)
                ReadPvpMatchStartPlayerV342(packet, i);
        }

        // Element reader for 3.4.2/3.4.3 (3.4.2: [addr] len 0x657;
        // 3.4.3: [addr] len 0x4fd). The two element wires are identical
        // apart from client-internal code layout: vec@0x48 = PG + U32 (the
        // 3.4.4/3.4.5 element adds a second U32 per vec@0x48 entry). The tree
        // node, the bit7/bit6 tail gates, and the gate2 sub-wire are identical
        // to the 3.4.4/3.4.5 element (3.4.2 inlines gate2 with more call
        // sites; 3.4.3 calls a sub-reader - same wire either way).
        public static void ReadPvpMatchStartPlayerV342(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("PlayerGuid", idx);
            packet.ReadByte("Flags", idx);

            uint array1Count = packet.ReadUInt32("Array1Count", idx);
            uint array2Count = packet.ReadUInt32("Array2Count", idx);
            uint array3Count = packet.ReadUInt32("Array3Count", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadUInt32("UnkUInt32_3", idx);
            packet.ReadUInt32("UnkUInt32_4", idx);
            uint array4Count = packet.ReadUInt32("Array4Count", idx);
            uint array5Count = packet.ReadUInt32("Array5Count", idx);

            for (uint j = 0; j < array4Count; j++)
                packet.ReadUInt32("Array4", j, idx);
            for (uint j = 0; j < array5Count; j++)
                packet.ReadUInt32("Array5", j, idx);

            uint treeCount = packet.ReadUInt32("TreeCount", idx);
            uint array6Count = packet.ReadUInt32("Array6Count", idx);

            for (uint j = 0; j < array1Count; j++)
                packet.ReadUInt32("Array1", j, idx);
            for (uint j = 0; j < array2Count; j++)
                packet.ReadUInt32("Array2", j, idx);
            for (uint j = 0; j < array3Count; j++)
            {
                packet.ReadPackedGuid128("Array3Guid", j, idx);
                packet.ReadUInt32("Array3Field1", j, idx);
            }
            for (uint j = 0; j < array6Count; j++)
                packet.ReadUInt32("Array6", j, idx);
            for (uint j = 0; j < treeCount; j++)
                ReadPvpMatchStartTreeNode(packet, j, idx);

            byte flags2 = packet.ReadByte("Flags2", idx);
            if ((flags2 & 0x80) != 0)
            {
                // gate1 = flags2 bit7
                uint tailArray1Count = packet.ReadUInt32("TailArray1Count", idx);
                uint tailArray2Count = packet.ReadUInt32("TailArray2Count", idx);
                for (uint j = 0; j < tailArray1Count; j++)
                {
                    packet.ReadUInt32("TailArray1Field1", j, idx);
                    packet.ReadUInt16("TailArray1Field2", j, idx);
                    packet.ReadByte("TailArray1Field3", j, idx);
                }
                for (uint j = 0; j < tailArray2Count; j++)
                {
                    packet.ReadUInt32("TailArray2Field1", j, idx);
                    packet.ReadByte("TailArray2Field2", j, idx);
                    packet.ReadByte("TailArray2Field3", j, idx);
                }
            }
            if ((flags2 & 0x40) != 0)
            {
                // gate2 = flags2 bit6
                packet.ReadUInt32("TailStructField1", idx);
                packet.ReadUInt32("TailStructField2", idx);
                uint g1 = packet.ReadUInt32("TailStructArray1Count", idx);
                uint g2 = packet.ReadUInt32("TailStructArray2Count", idx);
                uint g3 = packet.ReadUInt32("TailStructArray3Count", idx);
                for (uint j = 0; j < g1; j++)
                    packet.ReadUInt32("TailStructArray1", j, idx);
                for (uint j = 0; j < g2; j++)
                {
                    packet.ReadUInt32("TailStructArray2Field1", j, idx);
                    packet.ReadUInt32("TailStructArray2Field2", j, idx);
                }
                for (uint j = 0; j < g3; j++)
                {
                    packet.ReadUInt32("TailStructArray3Field1", j, idx);
                    packet.ReadUInt32("TailStructArray3Field2", j, idx);
                    packet.ReadUInt32("TailStructArray3Field3", j, idx);
                }
            }
        }

        // SMSG_PVP_MATCH_START 3.4.0a variant (opcode 0x2952; builds
        // [45327, 45854)). The top-level header matches the 3.4.0b/3.4.1/3.4.2
        // variant (three U32 + U8 bit7 + U32 count + U64), but the element
        // reader has SIX vectors, not seven: the c150/vec@0x150 vector (the
        // Array6Count read + the Array6 fill loop between the vec@0x48 and the
        // tree) is absent. Proven binary state equality: 3.4.0.45327 case
        // [addr] / driver [addr] / element [addr] (len 0x5d7,
        // stride 0x150); the 3.4.0a upper bound 45772 element structure is
        // IDENTICAL to 45327. The 45854 split adds the c150 vector (element
        // len 0x657, stride 0x168). The tree node, the bit7/bit6 tail gates,
        // and the gate2 sub-wire match the 3.4.2 element. Field roles beyond
        // widths are unproven; no .pkt capture exists, so this is validated by
        // deterministic round-trip tests only.
        //
        // NOTE: the 3.4.0 ptr/beta builds below 45327 (44832/45166/45189/
        // 45264) have no CDN binary and are unverified; they are deliberately
        // NOT covered by this registration.
        [Parser(Opcode.SMSG_PVP_MATCH_START, ClientVersionBuild.V3_4_0_45327, ClientVersionBuild.V3_4_0_45854)]
        public static void HandlePvpMatchStart340a(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32");
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadByte("UnkByte"); // bit7 -> client-internal record field
            uint playerCount = packet.ReadUInt32("PlayerCount");
            packet.ReadUInt64("UnkUInt64");

            for (uint i = 0; i < playerCount; i++)
                ReadPvpMatchStartPlayer340a(packet, i);
        }

        // Element reader for 3.4.0a ([addr], len 0x5d7). Identical to
        // ReadPvpMatchStartPlayerV342 except the c150/Array6 vector is absent
        // (no Array6Count read after TreeCount, no Array6 fill loop between the
        // vec@0x48 and the tree loops).
        public static void ReadPvpMatchStartPlayer340a(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("PlayerGuid", idx);
            packet.ReadByte("Flags", idx);

            uint array1Count = packet.ReadUInt32("Array1Count", idx);
            uint array2Count = packet.ReadUInt32("Array2Count", idx);
            uint array3Count = packet.ReadUInt32("Array3Count", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadUInt32("UnkUInt32_3", idx);
            packet.ReadUInt32("UnkUInt32_4", idx);
            uint array4Count = packet.ReadUInt32("Array4Count", idx);
            uint array5Count = packet.ReadUInt32("Array5Count", idx);

            for (uint j = 0; j < array4Count; j++)
                packet.ReadUInt32("Array4", j, idx);
            for (uint j = 0; j < array5Count; j++)
                packet.ReadUInt32("Array5", j, idx);

            uint treeCount = packet.ReadUInt32("TreeCount", idx);
            // 3.4.0a has no c150/Array6 vector here (3.4.0b+ read Array6Count).

            for (uint j = 0; j < array1Count; j++)
                packet.ReadUInt32("Array1", j, idx);
            for (uint j = 0; j < array2Count; j++)
                packet.ReadUInt32("Array2", j, idx);
            for (uint j = 0; j < array3Count; j++)
            {
                packet.ReadPackedGuid128("Array3Guid", j, idx);
                packet.ReadUInt32("Array3Field1", j, idx);
            }
            // 3.4.0a has no Array6 fill loop here (3.4.0b+ fill it).
            for (uint j = 0; j < treeCount; j++)
                ReadPvpMatchStartTreeNode(packet, j, idx);

            byte flags2 = packet.ReadByte("Flags2", idx);
            if ((flags2 & 0x80) != 0)
            {
                // gate1 = flags2 bit7
                uint tailArray1Count = packet.ReadUInt32("TailArray1Count", idx);
                uint tailArray2Count = packet.ReadUInt32("TailArray2Count", idx);
                for (uint j = 0; j < tailArray1Count; j++)
                {
                    packet.ReadUInt32("TailArray1Field1", j, idx);
                    packet.ReadUInt16("TailArray1Field2", j, idx);
                    packet.ReadByte("TailArray1Field3", j, idx);
                }
                for (uint j = 0; j < tailArray2Count; j++)
                {
                    packet.ReadUInt32("TailArray2Field1", j, idx);
                    packet.ReadByte("TailArray2Field2", j, idx);
                    packet.ReadByte("TailArray2Field3", j, idx);
                }
            }
            if ((flags2 & 0x40) != 0)
            {
                // gate2 = flags2 bit6
                packet.ReadUInt32("TailStructField1", idx);
                packet.ReadUInt32("TailStructField2", idx);
                uint g1 = packet.ReadUInt32("TailStructArray1Count", idx);
                uint g2 = packet.ReadUInt32("TailStructArray2Count", idx);
                uint g3 = packet.ReadUInt32("TailStructArray3Count", idx);
                for (uint j = 0; j < g1; j++)
                    packet.ReadUInt32("TailStructArray1", j, idx);
                for (uint j = 0; j < g2; j++)
                {
                    packet.ReadUInt32("TailStructArray2Field1", j, idx);
                    packet.ReadUInt32("TailStructArray2Field2", j, idx);
                }
                for (uint j = 0; j < g3; j++)
                {
                    packet.ReadUInt32("TailStructArray3Field1", j, idx);
                    packet.ReadUInt32("TailStructArray3Field2", j, idx);
                    packet.ReadUInt32("TailStructArray3Field3", j, idx);
                }
            }
        }
    }
}
