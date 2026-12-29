using System;
using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class LfgHandler
    {
        public static void ReadCliRideTicket(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("RequesterGuid", idx);
            packet.ReadInt32("Id", idx);
            packet.ReadInt32("Type", idx);
            packet.ReadTime64("Time", idx);
            packet.ResetBitReader();
            packet.ReadBit("Unknown925", idx);
        }

        public static void ReadLFGListBlacklistEntry(Packet packet, params object[] indexes)
        {
            packet.ReadInt32("ActivityID", indexes);
            packet.ReadInt32("Reason", indexes);
        }

        public static void ReadLFGBlackList(Packet packet, params object[] idx)
        {
            packet.ResetBitReader();
            var hasPlayerGuid = packet.ReadBit("HasPlayerGuid", idx);
            var lfglackListCount = packet.ReadUInt32("LFGBlackListCount", idx);

            if (hasPlayerGuid)
                packet.ReadPackedGuid128("PlayerGuid", idx);

            for (var i = 0; i < lfglackListCount; ++i)
            {
                packet.ReadUInt32("Slot", idx, i);
                packet.ReadUInt32("Reason", idx, i);
                packet.ReadInt32("SubReason1", idx, i);
                packet.ReadInt32("SubReason2", idx, i);
                packet.ReadUInt32("SoftLock", idx, i);
            }
        }

        public static void ReadLfgPlayerQuestReward(Packet packet, params object[] idx)
        {
            packet.ReadByte("Mask", idx);
            packet.ReadInt32("RewardMoney", idx);
            packet.ReadInt32("RewardXP", idx);

            var itemCount = packet.ReadUInt32("ItemCount", idx);
            var currencyCount = packet.ReadUInt32("CurrencyCount", idx);
            var bonusCurrencyCount = packet.ReadUInt32("BonusCurrency", idx);

            // Item
            for (var k = 0; k < itemCount; ++k)
            {
                packet.ReadInt32<ItemId>("ItemID", idx, k);
                packet.ReadInt32("Quantity", idx, k);
            }

            // Currency
            for (var k = 0; k < currencyCount; ++k)
            {
                packet.ReadInt32("CurrencyID", idx, k);
                packet.ReadInt32("Quantity", idx, k);
            }

            // BonusCurrency
            for (var k = 0; k < bonusCurrencyCount; ++k)
            {
                packet.ReadInt32("CurrencyID", idx, k);
                packet.ReadInt32("Quantity", idx, k);
            }

            packet.ResetBitReader();

            var hasRewardSpellId = packet.ReadBit("HasRewardSpellID", idx);
            var hasUnused1 = packet.ReadBit();
            var hasUnused2 = packet.ReadBit();
            var hasHonor = packet.ReadBit("HasHonor", idx);

            if (hasRewardSpellId)
                packet.ReadInt32("RewardSpellID", idx);

            if (hasUnused1)
                packet.ReadInt32("Unused1", idx);

            if (hasUnused2)
                packet.ReadUInt64("Unused2");

            if (hasHonor)
                packet.ReadInt32("Honor", idx);
        }

        public static void ReadLfgBootInfo(Packet packet, params object[] idx)
        {
            packet.ReadBit("VoteInProgress", idx);
            packet.ReadBit("VotePassed", idx);
            packet.ReadBit("MyVoteCompleted", idx);
            packet.ReadBit("MyVote", idx);

            uint len = packet.ReadBits(9);
            packet.ReadPackedGuid128("Target", idx);
            packet.ReadUInt32("TotalVotes", idx);
            packet.ReadUInt32("BootVotes", idx);
            packet.ReadInt32("TimeLeft", idx);
            packet.ReadUInt32("VotesNeeded", idx);
            packet.ReadWoWString("Reason", len, idx);
        }

        public static void ReadLFGPlayerRewards(Packet packet, params object[] indexes)
        {
            packet.ResetBitReader();
            var hasRewardItem = packet.ReadBit();
            var hasRewardCurrency = packet.ReadBit();
            if (hasRewardItem)
                Substructures.ItemHandler.ReadItemInstance(packet, indexes);
            packet.ReadUInt32("Quantity", indexes);
            packet.ReadInt32("BonusQuantity", indexes);
            if (hasRewardCurrency)
                packet.ReadInt32("RewardCurrency", indexes);
        }

        public static void ReadLFGRoleCheckUpdateMember(Packet packet, params object[] idx)
        {
            packet.ResetBitReader();
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadByteE<LfgRoleFlag>("RolesDesired", idx);
            packet.ReadByte("Level", idx);
            packet.ReadBit("RoleCheckComplete", idx);
        }

        [Parser(Opcode.CMSG_DF_GET_SYSTEM_INFO, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLFGLockInfoRequest(Packet packet)
        {
            packet.ReadBit("Player");
            if (packet.ReadBit())
                packet.ReadByte("PartyIndex");
        }

        [Parser(Opcode.SMSG_LFG_LIST_UPDATE_BLACKLIST, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLFGListUpdateBlacklist(Packet packet)
        {
            var count = packet.ReadInt32("BlacklistEntryCount");
            for (int i = 0; i < count; i++)
                ReadLFGListBlacklistEntry(packet, i, "ListBlacklistEntry");
        }

        [Parser(Opcode.SMSG_LFG_PLAYER_INFO, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgPlayerLockInfoResponse(Packet packet)
        {
            var dungeonCount = packet.ReadInt32("DungeonCount");

            ReadLFGBlackList(packet, "LFGBlackList");

            // LfgPlayerDungeonInfo
            for (var i = 0; i < dungeonCount; ++i)
            {
                packet.ReadUInt32("Slot", i);
                packet.ReadInt32("CompletionQuantity", i);
                packet.ReadInt32("CompletionLimit", i);
                packet.ReadInt32("CompletionCurrencyID", i);
                packet.ReadInt32("SpecificQuantity", i);
                packet.ReadInt32("SpecificLimit", i);
                packet.ReadInt32("OverallQuantity", i);
                packet.ReadInt32("OverallLimit", i);
                packet.ReadInt32("PurseWeeklyQuantity", i);
                packet.ReadInt32("PurseWeeklyLimit", i);
                packet.ReadInt32("PurseQuantity", i);
                packet.ReadInt32("PurseLimit", i);
                packet.ReadInt32("Quantity", i);
                packet.ReadUInt32("CompletedMask", i);
                packet.ReadUInt32("EncounterMask", i);
                var shortageRewardCount = packet.ReadInt32("ShortageRewardCount", i);

                packet.ResetBitReader();

                packet.ReadBit("FirstReward", i);
                packet.ReadBit("ShortageEligible", i);

                ReadLfgPlayerQuestReward(packet, i, "Rewards");
                for (var j = 0; j < shortageRewardCount; ++j)
                    ReadLfgPlayerQuestReward(packet, i, j, "ShortageReward");
            }
        }

        [Parser(Opcode.SMSG_LFG_BOOT_PLAYER, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgBootPlayer(Packet packet)
        {
            ReadLfgBootInfo(packet);
        }

        [Parser(Opcode.SMSG_LFG_JOIN_RESULT, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgJoinResult(Packet packet)
        {
            ReadCliRideTicket(packet);

            packet.ReadByte("Result");
            packet.ReadByte("ResultDetail");

            var blackListCount = packet.ReadInt32("BlackListCount");
            var blackListNamesCount = packet.ReadUInt32("BlackListNamesCount");

            for (int i = 0; i < blackListCount; i++)
                ReadLFGBlackList(packet, i, "LFGBlackList");


            int[] blackListNamesLengths = new int[blackListNamesCount];
            for (int i = 0; i < blackListNamesCount; i++)
            {
                blackListNamesLengths[i] = (int)packet.ReadBits(24);
            }

            for (int i = 0; i < blackListNamesCount; i++)
            {
                packet.ReadDynamicString(blackListNamesLengths[i]);
            }
        }

        [Parser(Opcode.SMSG_LFG_OFFER_CONTINUE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgOfferContinue(Packet packet)
        {
            packet.ReadLfgEntry("LfgEntry");
        }

        [Parser(Opcode.SMSG_LFG_PARTY_INFO, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgPartyInfo(Packet packet)
        {
            var blackListCount = packet.ReadInt32("BlackListCount");
            for (var i = 0; i < blackListCount; i++)
                ReadLFGBlackList(packet, i);
        }

        [Parser(Opcode.SMSG_LFG_PLAYER_REWARD, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgPlayerReward(Packet packet)
        {
            packet.ReadUInt32("QueuedSlot");
            packet.ReadUInt32("ActualSlot");
            packet.ReadInt32("RewardMoney");
            packet.ReadInt32("AddedXP");

            var count = packet.ReadInt32("RewardsCount");
            for (var i = 0; i < count; ++i)
                ReadLFGPlayerRewards(packet, i, "LFGPlayerRewards");
        }

        [Parser(Opcode.SMSG_LFG_PROPOSAL_UPDATE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgProposalUpdate(Packet packet)
        {
            ReadCliRideTicket(packet);

            packet.ReadUInt64("InstanceID");
            packet.ReadUInt32("ProposalID");
            packet.ReadUInt32("Slot");
            packet.ReadSByte("State");
            packet.ReadUInt32("CompletedMask");
            packet.ReadUInt32("EncounterMask");

            var playerCount = packet.ReadUInt32("PlayersCount");
            packet.ReadByte("Unused");

            packet.ResetBitReader();
            packet.ReadBit("ValidCompletedMask");
            packet.ReadBit("ProposalSilent");
            packet.ReadBit("IsRequeue");

            for (var i = 0; i < playerCount; i++)
            {
                packet.ReadByte("Roles", i);

                packet.ResetBitReader();

                packet.ReadBit("Me", i);
                packet.ReadBit("SameParty", i);
                packet.ReadBit("MyParty", i);
                packet.ReadBit("Responded", i);
                packet.ReadBit("Accepted", i);
            }
        }

        [Parser(Opcode.SMSG_LFG_QUEUE_STATUS, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgQueueStatusUpdate(Packet packet)
        {
            ReadCliRideTicket(packet);

            packet.ReadInt32("Slot");
            packet.ReadInt32("AvgWaitTimeMe");
            packet.ReadInt32("AvgWaitTime");

            for (int i = 0; i < 3; i++)
            {
                packet.ReadInt32("AvgWaitTimeByRole", i);
                packet.ReadByte("LastNeeded", i);
            }

            packet.ReadInt32("QueuedTime");
        }

        [Parser(Opcode.SMSG_LFG_ROLE_CHECK_UPDATE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgRoleCheck(Packet packet)
        {
            packet.ReadByte("PartyIndex");
            packet.ReadByteE<LfgRoleCheckStatus>("RoleCheckStatus");
            var joinSlotsCount = packet.ReadUInt32("JoinSlotsCount");
            var bgQueueIdsCount = packet.ReadUInt32("BgQueueIDCount");
            packet.ReadInt32("GroupFinderActivityID");
            var membersCount = packet.ReadUInt32("MembersCount");

            for (var i = 0; i < joinSlotsCount; ++i)
                packet.ReadUInt32("JoinSlot", i);

            for (var i = 0; i < bgQueueIdsCount; i++)
                BattlegroundHandler.ReadPackedBattlegroundQueueTypeID(packet);

            packet.ResetBitReader();
            packet.ReadBit("IsBeginning");
            packet.ReadBit("ShowRoleCheck");

            for (var i = 0; i < membersCount; ++i)
                ReadLFGRoleCheckUpdateMember(packet, i, "Members");
        }

        [Parser(Opcode.SMSG_LFG_TELEPORT_DENIED, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLFGTeleportDenied(Packet packet)
        {
            packet.ReadBits("Reason", 4);
        }

        [Parser(Opcode.SMSG_LFG_UPDATE_STATUS, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgUpdateStatus(Packet packet)
        {
            ReadCliRideTicket(packet);

            packet.ReadByte("SubType");
            packet.ReadByte("Reason");
            var slotsCount = packet.ReadInt32("SlotsCount");
            packet.ReadByte("RequestedRoles");
            var suspendedPlayersCount = packet.ReadInt32("SuspendedPlayersCount");
            packet.ReadUInt32<MapId>("QueueMapID");

            for (int i = 0; i < slotsCount; i++)
                packet.ReadInt32("Slots", i);

            for (int i = 0; i < suspendedPlayersCount; i++)
                packet.ReadPackedGuid128("SuspendedPlayers", i);

            packet.ResetBitReader();

            packet.ReadBit("IsParty");
            packet.ReadBit("NotifyUI");
            packet.ReadBit("Joined");
            packet.ReadBit("LfgJoined");
            packet.ReadBit("Queued");
            packet.ReadBit("Unused");
        }

        [Parser(Opcode.SMSG_ROLE_CHOSEN, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleRoleChosen(Packet packet)
        {
            packet.ReadPackedGuid128("Player");
            packet.ReadByteE<LfgRoleFlag>("RoleMask");
            packet.ReadBit("Accepted");
        }

        [Parser(Opcode.CMSG_DF_BOOT_PLAYER_VOTE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleDFBootPlayerVote(Packet packet)
        {
            packet.ReadBit("Vote");
        }

        [Parser(Opcode.CMSG_DF_JOIN, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleDFJoin(Packet packet)
        {
            packet.ReadBit("QueueAsGroup");
            var hasPartyIndex = packet.ReadBit();
            packet.ReadBit("Mercenary");
            packet.ResetBitReader();

            packet.ReadByteE<LfgRoleFlag>("Roles");
            var slotsCount = packet.ReadInt32();

            if (hasPartyIndex)
                packet.ReadByte("PartyIndex");

            for (var i = 0; i < slotsCount; ++i)
                packet.ReadUInt32("Slot", i);
        }

        [Parser(Opcode.CMSG_DF_LEAVE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleDFLeave(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket");
        }

        [Parser(Opcode.CMSG_DF_PROPOSAL_RESPONSE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleDFProposalResponse(Packet packet)
        {
            ReadCliRideTicket(packet);
            packet.ReadInt64("InstanceID");
            packet.ReadInt32("ProposalID");

            packet.ResetBitReader();
            packet.ReadBit("Accepted");
        }

        [Parser(Opcode.CMSG_DF_SET_ROLES, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleDFSetRoles(Packet packet)
        {
            var hasPartyIndex = packet.ReadBit();
            packet.ReadByteE<LfgRoleFlag>("RolesDesired");

            if (hasPartyIndex)
                packet.ReadByte("PartyIndex");
        }

        [Parser(Opcode.CMSG_DF_TELEPORT, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleDFTeleport(Packet packet)
        {
            packet.ReadBit("TeleportOut");
        }

        [Parser(Opcode.SMSG_LFG_LIST_UPDATE_EXPIRATION)]
        public static void HandleLfgListUpdateExpiration(Packet packet)
        {
            ReadCliRideTicket(packet, "Ticket");
            packet.ReadTime64("TimeoutTime");
            packet.ReadByte("Status");
        }

        [Parser(Opcode.SMSG_OPEN_LFG_DUNGEON_FINDER)]
        public static void HandleOpenLfgFinder(Packet packet)
        {
            packet.ReadLfgEntry("LfgEntry");
        }

        [Parser(Opcode.CMSG_LFG_LIST_APPLY_TO_GROUP)]
        public static void HandleLfgListApplyToGroup(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket");
            packet.ReadInt32("GroupFinderActivityId");
            packet.ReadByteE<LfgRoleFlag>("Roles");
            packet.ResetBitReader();
            var len = packet.ReadBits(8);
            packet.ReadWoWString("Comment", len);
        }

        [Parser(Opcode.CMSG_LFG_LIST_CANCEL_APPLICATION)]
        public static void HandleLfgListCancelApplication(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket");
        }

        [Parser(Opcode.CMSG_LFG_LIST_DECLINE_APPLICANT)]
        public static void HandleLfgListDeclineApplicant(Packet packet)
        {
            ReadCliRideTicket(packet, "LFGListRideTicket");
            ReadCliRideTicket(packet, "ApplicationRideTicket");
        }

        [Parser(Opcode.CMSG_LFG_LIST_INVITE_APPLICANT, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgListInviteApplicant(Packet packet)
        {
            ReadCliRideTicket(packet, "LFGListRideTicket");
            var memberNum = packet.ReadUInt32("PartyMemberNum");

            for (int i = 0; i < memberNum; i++)
            {
                packet.ReadPackedGuid128("PlayerGUID", i);
                packet.ReadByteE<LfgRoleFlag>("ChosenRoles", i);
            }

            ReadCliRideTicket(packet, "ApplicationRideTicket");
        }

        [Parser(Opcode.CMSG_LFG_LIST_INVITE_RESPONSE)]
        public static void HandleLFGListInviteResponse(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket");

            packet.ResetBitReader();
            packet.ReadBit("Accept");
        }

        [Parser(Opcode.CMSG_LFG_LIST_LEAVE)]
        public static void HandleLFGListLeave(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket");
        }

        [Parser(Opcode.CMSG_LFG_LIST_GET_STATUS, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_REQUEST_LFG_LIST_BLACKLIST, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.CMSG_DF_GET_JOIN_STATUS, ClientVersionBuild.V3_4_4_59817)]
        [Parser(Opcode.SMSG_LFG_DISABLED, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgZero(Packet packet)
        {
        }

        [Parser(Opcode.SMSG_PARTY_NOTIFY_LFG_LEADER_CHANGE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandlePartyNotifyLfgLeaderChange(Packet packet)
        {
            packet.ReadToEnd();
        }

        [Parser(Opcode.SMSG_LFG_READY_CHECK_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleLfgReadyCheckResult(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_LFG_EXPAND_SEARCH_PROMPT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleLfgExpandSearchPrompt(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket");
        }

        [Parser(Opcode.SMSG_LFG_INSTANCE_SHUTDOWN_COUNTDOWN, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleLfgInstanceShutdownCountdown(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket");
            packet.ReadUInt32("Timer");
        }

        [Parser(Opcode.SMSG_SET_DF_FAST_LAUNCH_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleSetDfFastLaunchResult(Packet packet)
        {
            packet.ReadBit("UnkBool");
        }

        [Parser(Opcode.SMSG_LFG_LIST_JOIN_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_5_61815)]
        public static void HandleLfgListJoinResultLegacy(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket");
            packet.ReadByte("ResultId");
            packet.ReadByte("Unk");
        }

        [Parser(Opcode.SMSG_LFG_LIST_JOIN_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_5_61815)]
        public static void HandleLfgListJoinResult(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket");
            packet.ReadInt32("ResultId");
            packet.ReadByte("Unk");
        }

        [Parser(Opcode.SMSG_LFG_LIST_SEARCH_STATUS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleLfgListSearchStatus(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket");
            packet.ReadByte("Reason");
            packet.ResetBitReader();
            packet.ReadBit("UnkBit");
        }

        [Parser(Opcode.SMSG_LFG_READY_CHECK_UPDATE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_3_51666)]
        public static void HandleLfgReadyCheckUpdateLegacy(Packet packet)
        {
            packet.ReadByte("UnkByte_1");
            packet.ReadByte("UnkByte_2");
            packet.ReadUInt64("UnkUInt64");
            var count = packet.ReadUInt32("Count");
            packet.ReadBit("UnkBool_1");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadPackedGuid128("Guid", i);
                packet.ResetBitReader();
                packet.ReadBit("UnkBool_2", i);
                packet.ReadBit("UnkBool_3", i);
            }
        }

        [Parser(Opcode.SMSG_LFG_READY_CHECK_UPDATE, ClientBranch.WotLK, ClientVersionBuild.V3_4_3_51666)]
        public static void HandleLfgReadyCheckUpdate(Packet packet)
        {
            packet.ReadByte("UnkByte_1");
            packet.ReadByte("UnkByte_2");
            var count1 = packet.ReadUInt32("Count1");
            var count2 = packet.ReadUInt32("Count2");
            for (var i = 0u; i < count1; ++i)
                packet.ReadUInt64("UnkUInt64", i);
            packet.ReadBit("UnkBool_1");
            for (var i = 0u; i < count2; ++i)
            {
                packet.ReadPackedGuid128("Guid", i);
                packet.ResetBitReader();
                packet.ReadBit("UnkBool_2", i);
                packet.ReadBit("UnkBool_3", i);
            }
        }

        [Parser(Opcode.SMSG_LFG_LIST_APPLICATION_STATUS_UPDATE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166, ClientVersionBuild.V3_4_5_61815)]
        public static void HandleLfgListApplicationStatusUpdateLegacy(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket_1");
            packet.ReadUInt64("UnkUInt64");
            packet.ReadByte("UnkByte_1");
            packet.ReadByte("UnkByte_2");
            ReadCliRideTicket(packet, "RideTicket_2");
            packet.ResetBitReader();
            packet.ReadBits("UnkBits", 4);
        }

        [Parser(Opcode.SMSG_LFG_LIST_APPLICATION_STATUS_UPDATE, ClientBranch.WotLK, ClientVersionBuild.V3_4_5_61815)]
        public static void HandleLfgListApplicationStatusUpdate(Packet packet)
        {
            ReadCliRideTicket(packet, "RideTicket_1");
            packet.ReadUInt64("UnkUInt64");
            packet.ReadUInt32("UnkUInt32");
            packet.ReadByte("UnkByte");
            ReadCliRideTicket(packet, "RideTicket_2");
            packet.ResetBitReader();
            packet.ReadBits("UnkBits", 4);
        }

        [Parser(Opcode.SMSG_LFG_LIST_UPDATE_STATUS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleLfgListUpdateStatus(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            packet.ReadUInt32("UnkUInt32_1");
            packet.ReadUInt32("UnkUInt32_2");
            packet.ReadUInt64("UnkUInt64_1");
            packet.ReadByte("UnkFlagByte_1");
            packet.ReadUInt64("UnkUInt64_2");
            packet.ReadByte("UnkByte");

            if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_3_51666))
                BattlegroundHandler.ReadQueueSummaryNestedStandard(packet, "Data");
            else if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                BattlegroundHandler.ReadQueueSummaryNested343(packet, "Data");
            else
                BattlegroundHandler.ReadQueueSummaryNested344(packet, "Data");

            packet.ReadByte("UnkFlagByte_2");
        }

        [Parser(Opcode.SMSG_LFG_LIST_SEARCH_RESULTS, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleLfgListSearchResults(Packet packet)
        {
            packet.ReadUInt16("UnkUInt16");
            var count = packet.ReadUInt32("EntryCount");
            for (var i = 0u; i < count; ++i)
            {
                if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_2_50063))
                    BattlegroundHandler.ReadQueueSummaryTag1Legacy(packet, i);
                else if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_3_51666))
                    BattlegroundHandler.ReadQueueSummaryTag1_342(packet, i);
                else if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                    BattlegroundHandler.ReadQueueSummaryTag1_343(packet, i);
                else
                    BattlegroundHandler.ReadQueueSummaryTag1_344(packet, i);
            }
        }

        private static void ReadLfgListSearchResultUpdateMemberLegacy(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadByte("UnkByte_1", idx);
            packet.ReadByte("UnkByte_2", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadByte("UnkByte_3", idx);
            packet.ResetBitReader();
            packet.ReadBit("UnkBit", idx);
            packet.ResetBitReader();
        }

        private static void ReadLfgListSearchResultUpdateMember(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadByte("UnkByte_1", idx);
            packet.ReadByte("UnkByte_2", idx);
            packet.ReadByte("UnkByte_3", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadByte("UnkByte_4", idx);
            packet.ResetBitReader();
            packet.ReadBit("UnkBit", idx);
            packet.ResetBitReader();
        }

        private static void ReadLfgListSearchResultUpdateJoinLegacy(Packet packet, params object[] idx)
        {
            var activityCount = packet.ReadUInt32("ActivityCount", idx);
            packet.ReadSingle("RequiredItemLevel", idx);
            packet.ReadUInt32("RequiredHonorLevel", idx);
            for (var i = 0u; i < activityCount; ++i)
                packet.ReadUInt32("ActivityID", idx, i);

            packet.ResetBitReader();
            var nameLength = packet.ReadBits("NameLength", 10, idx);
            var commentLength = packet.ReadBits("CommentLength", 11, idx);
            var voiceChatLength = packet.ReadBits("VoiceChatLength", 8, idx);
            packet.ReadBit("UnkFlag_1", idx);
            packet.ReadBit("UnkFlag_2", idx);
            packet.ReadBit("UnkFlag_3", idx);
            packet.ReadBit("UnkFlag_4", idx);
            var hasQuest = packet.ReadBit("HasQuest", idx);
            var hasExtraBit = packet.ReadBit("UnkFlag_6", idx);
            if (hasExtraBit)
                packet.ReadBit("UnkFlag_7", idx);
            packet.ResetBitReader();

            packet.ReadWoWString("Name", nameLength, idx);
            packet.ReadWoWString("Comment", commentLength, idx);
            packet.ReadWoWString("VoiceChat", voiceChatLength, idx);
            if (hasQuest)
                packet.ReadUInt32("QuestID", idx);
            packet.ResetBitReader();
        }

        private static void ReadLfgListSearchResultUpdateJoin343(Packet packet, params object[] idx)
        {
            packet.ReadInt32("GroupFinderActivityId", idx);
            packet.ReadSingle("RequiredItemLevel", idx);
            packet.ReadUInt32("RequiredHonorLevel", idx);

            packet.ResetBitReader();
            var nameLength = packet.ReadBits("NameLength", 10, idx);
            var commentLength = packet.ReadBits("CommentLength", 11, idx);
            var voiceChatLength = packet.ReadBits("VoiceChatLength", 8, idx);
            packet.ReadBits(4);
            var f5 = packet.ReadBit("UnkFlag_5", idx);
            var f6 = packet.ReadBit("UnkFlag_6", idx);
            var f7 = packet.ReadBit("UnkFlag_7", idx);
            var f8 = packet.ReadBit("UnkFlag_8", idx);
            var f9 = packet.ReadBit("UnkFlag_9", idx);
            var f10 = packet.ReadBit("UnkFlag_10", idx);
            if (f9)
                packet.ReadBit("UnkExtraBit", idx);
            packet.ResetBitReader();

            packet.ReadWoWString("Name", nameLength, idx);
            packet.ReadWoWString("Comment", commentLength, idx);
            packet.ReadWoWString("VoiceChat", voiceChatLength, idx);
            if (f5)
                packet.ReadUInt32("UnkUInt32_1", idx);
            if (f6)
                packet.ReadUInt32("UnkUInt32_2", idx);
            if (f7)
                packet.ReadUInt32("UnkUInt32_3", idx);
            if (f8)
                packet.ReadByte("UnkByte_1", idx);
            if (f10)
                packet.ReadByte("UnkByte_2", idx);
            packet.ResetBitReader();
        }

        private static void ReadLfgListSearchResultUpdateJoin344(Packet packet, params object[] idx)
        {
            packet.ResetBitReader();
            var activityCount = packet.ReadBits("ActivityCount", 5, idx);
            var nameLength = packet.ReadBits("NameLength", 10, idx);
            var commentLength = packet.ReadBits("CommentLength", 11, idx);
            var voiceChatLength = packet.ReadBits("VoiceChatLength", 8, idx);
            packet.ReadBits(4);
            var f5 = packet.ReadBit("UnkFlag_5", idx);
            var f6 = packet.ReadBit("UnkFlag_6", idx);
            var f7 = packet.ReadBit("UnkFlag_7", idx);
            var f8 = packet.ReadBit("UnkFlag_8", idx);
            packet.ReadBit();
            packet.ResetBitReader();

            packet.ReadSingle("UnkSingle_1", idx);
            packet.ReadSingle("UnkSingle_2", idx);
            var nestedCount = packet.ReadUInt32("UnkNestedCount", idx);
            for (var i = 0u; i < nestedCount; ++i)
            {
                packet.ReadUInt32("UnkUInt32_1", idx, i);
                packet.ReadSingle("UnkSingle_3", idx, i);
                packet.ReadUInt32("UnkUInt32_2", idx, i);
                packet.ReadUInt32("UnkUInt32_3", idx, i);
                packet.ReadByte("UnkByte_1", idx, i);
                packet.ResetBitReader();
                packet.ReadBit("UnkBit", idx, i);
                packet.ResetBitReader();
            }

            packet.ReadUInt32("GroupFinderActivityId", idx);
            packet.ReadSingle("RequiredItemLevel", idx);
            for (var i = 0u; i < activityCount; ++i)
                packet.ReadUInt32("ActivityID", idx, i);

            packet.ReadWoWString("Name", nameLength, idx);
            packet.ReadWoWString("Comment", commentLength, idx);
            packet.ReadWoWString("VoiceChat", voiceChatLength, idx);
            if (f5)
                packet.ReadUInt32("UnkUInt32_4", idx);
            if (f6)
                packet.ReadUInt32("UnkUInt32_5", idx);
            if (f7)
                packet.ReadUInt32("UnkUInt32_6", idx);
            if (f8)
                packet.ReadByte("UnkByte_2", idx);
            packet.ResetBitReader();
        }

        private static void ReadLfgListSearchResultUpdateEntry(Packet packet, params object[] idx)
        {
            ReadCliRideTicket(packet, idx);
            packet.ResetBitReader();
            packet.ReadUInt32("SequenceNum", idx);
            var memberCount = packet.ReadUInt32("MemberCount", idx);
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_5_61815))
                packet.ReadByte("UnkByte_4", idx);

            packet.ResetBitReader();
            bool f1, f2, f3;
            bool f4 = false, f5 = false, f7 = false, f8 = false, f9 = false, f10 = false, f11 = false;
            if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
            {
                f1 = packet.ReadBit("UnkFlag_1", idx);
                f2 = packet.ReadBit("UnkFlag_2", idx);
                f3 = packet.ReadBit("UnkFlag_3", idx);
                var controlsExtra = packet.ReadBit("UnkFlag_4", idx);
                f5 = packet.ReadBit("UnkFlag_5", idx);
                packet.ReadBits(2);
                f8 = packet.ReadBit("UnkFlag_8", idx);
                f9 = packet.ReadBit("UnkFlag_9", idx);
                f10 = packet.ReadBit("UnkFlag_10", idx);
                f11 = packet.ReadBit("UnkFlag_11", idx);
                packet.ReadBits(5);
                packet.ReadBits(5);
                if (controlsExtra)
                    packet.ReadBit("UnkExtraBit", idx);
            }
            else
            {
                f1 = packet.ReadBit("UnkFlag_1", idx);
                f2 = packet.ReadBit("UnkFlag_2", idx);
                f3 = packet.ReadBit("UnkFlag_3", idx);
                f4 = packet.ReadBit("UnkFlag_4", idx);
                packet.ReadBits(2);
                f7 = packet.ReadBit("UnkFlag_7", idx);
                f8 = packet.ReadBit("UnkFlag_8", idx);
                f9 = packet.ReadBit("UnkFlag_9", idx);
                f10 = packet.ReadBit("UnkFlag_10", idx);
                packet.ReadBits(6);
                packet.ReadBits(3);
                if (f3)
                    packet.ReadBit("UnkExtraBit", idx);
            }
            packet.ResetBitReader();

            if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_3_51666))
                ReadLfgListSearchResultUpdateJoinLegacy(packet, idx);
            else if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
                ReadLfgListSearchResultUpdateJoin343(packet, idx);
            else
                ReadLfgListSearchResultUpdateJoin344(packet, idx);

            if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_4_59817))
            {
                if (f1)
                    packet.ReadPackedGuid128("LeaderGuid", idx);
                if (f2)
                    packet.ReadUInt32("VirtualRealmAddress", idx);
                if (f3)
                    packet.ReadUInt32("CompletedEncountersMask", idx);
                if (f5)
                    packet.ReadUInt32("UnkUInt32", idx);
                if (f8)
                    packet.ReadPackedGuid128("LastTouchedAny", idx);
                if (f9)
                    packet.ReadPackedGuid128("LastTouchedName", idx);
                if (f10)
                    packet.ReadPackedGuid128("LastTouchedComment", idx);
                if (f11)
                    packet.ReadPackedGuid128("LastTouchedVoiceChat", idx);
            }
            else
            {
                if (f1)
                    packet.ReadPackedGuid128("LeaderGuid", idx);
                if (f2)
                    packet.ReadUInt32("VirtualRealmAddress", idx);
                if (f4)
                    packet.ReadUInt32("CompletedEncountersMask", idx);
                if (f7)
                    packet.ReadPackedGuid128("LastTouchedAny", idx);
                if (f8)
                    packet.ReadPackedGuid128("LastTouchedName", idx);
                if (f9)
                    packet.ReadPackedGuid128("LastTouchedComment", idx);
                if (f10)
                    packet.ReadPackedGuid128("LastTouchedVoiceChat", idx);
            }

            for (var i = 0u; i < memberCount; ++i)
            {
                if (!ClientVersion.AddedInVersion(ClientVersionBuild.V3_4_2_50063))
                    ReadLfgListSearchResultUpdateMemberLegacy(packet, idx, i);
                else
                    ReadLfgListSearchResultUpdateMember(packet, idx, i);
            }
            packet.ResetBitReader();
        }

        [Parser(Opcode.SMSG_LFG_LIST_SEARCH_RESULTS_UPDATE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleLfgListSearchResultsUpdate(Packet packet)
        {
            var count = packet.ReadUInt32("EntryCount");
            for (var i = 0u; i < count; ++i)
                ReadLfgListSearchResultUpdateEntry(packet, i);
        }

        // SMSG_LFG_LIST_APPLICANT_LIST_UPDATE (0x2A2B) 3.4.0a-3.4.2 variant.
        // Decoded from the shipped 3.4.0.45327 (driver [addr], case
        // [addr] via dispatcher [addr]) and 3.4.2.50664 (driver
        // [addr], applicant loop in helper [addr]) clients; the two
        // bounds are wire-identical (matching helper lengths head 0x9a / setup
        // 0x8e / body 0x26d / member setup 0x109 / member resize 0x1c7 /
        // comment copy 0x10c). Name corroborated by TrinityCore (Opcodes.h
        // 0x49000F + Opcodes.cpp server handler), the WPP retail handler
        // (V7_0_3_22248 HandleLfgListApplicantListUpdate) and the contiguous
        // LFG_LIST opcode block (0x2A20-0x2A2E).
        //
        // The ticket head is ReadCliRideTicket (PG, U32 Id, U32 Type, U64
        // Time, U8 flags bit7). The applicant/member loops are count-driven;
        // the setup/body/cleanup helpers consume no wire. The applicant tail is
        // a 16-bit bit-field over two U8s read MSB-first by the WPP BitReader:
        // Status (4 bits = U8_1 >> 4), Listed (1 bit = U8_1 bit3), comment
        // length (8 bits = ((U8_1 & 0x07) << 5) | (U8_2 >> 3)), then the
        // comment string - matching the retail ReadBitsE(Status,4) +
        // ReadBit(Listed) + ReadBits(8) + ReadWoWString exactly (verified
        // against the WPP BitReader MSB-first semantics).
        //
        // The 3.4.x member-loop field set differs from retail (PG + 3xU32 +
        // 2xU8 + pair-vector + 2 floats vs retail VRA/ItemLevel/Level/
        // HonorLevel/roles + criteria pairs); field roles beyond widths are
        // unproven, so generic names are used. 3.4.3/3.4.4/3.4.5 are separate
        // deeper variants and are deliberately NOT registered here. No .pkt
        // capture exists; deterministic round-trip tests only. The 3.4.0
        // ptr/beta builds below 45327 (44832/45166/45189/45264) have no CDN
        // binary and are unverified, so they are not covered.
        [Parser(Opcode.SMSG_LFG_LIST_APPLICANT_LIST_UPDATE, ClientVersionBuild.V3_4_0_45327, ClientVersionBuild.V3_4_3_51505)]
        public static void HandleLfgListApplicantListUpdate(Packet packet)
        {
            ReadCliRideTicket(packet, "Ticket");
            var applicantCount = packet.ReadUInt32("ApplicantCount");
            packet.ReadUInt32("Result");

            for (var i = 0u; i < applicantCount; ++i)
            {
                ReadCliRideTicket(packet, i, "Ticket");
                packet.ReadPackedGuid128("Joiner", i);
                var memberCount = packet.ReadUInt32("MemberCount", i);

                for (var j = 0u; j < memberCount; ++j)
                    ReadLfgListApplicantMember(packet, i, j);

                packet.ResetBitReader();
                packet.ReadBitsE<LfgListApplicationStatus>("Status", 4, i);
                packet.ReadBit("Listed", i);
                var commentLength = packet.ReadBits(8);
                packet.ReadWoWString("Comment", commentLength, i);
                packet.ResetBitReader();
            }
        }

        // Applicant member (3.4.0-3.4.2): PG + 3xU32 + 2xU8 + a pair-vector
        // (U32 count + count x (U32 + U32), member helper [addr]) + two
        // floats (member helper [addr], read as U32 then stored via
        // movss). Field roles beyond widths are unproven.
        private static void ReadLfgListApplicantMember(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadByte("UnkByte", idx);
            packet.ReadByte("UnkByte_1", idx);

            var pairCount = packet.ReadUInt32("PairCount", idx);
            for (var k = 0u; k < pairCount; ++k)
            {
                packet.ReadUInt32("PairField1", idx, k);
                packet.ReadUInt32("PairField2", idx, k);
            }

            packet.ReadSingle("UnkSingle", idx);
            packet.ReadSingle("UnkSingle_1", idx);
        }

        // SMSG_LFG_LIST_APPLICANT_LIST_UPDATE (0x2A2B) 3.4.3 variant.
        // Decoded from the shipped 3.4.3.51666 (case [addr], applicant
        // helper [addr] len 0x299, head [addr] len 0x9a, member
        // sub-helpers [addr] len 0x71 / [addr] len 0x132) and
        // 3.4.3.58936 (case [addr], applicant helper [addr] len
        // 0x2f6, member sub-helpers [addr] len 0x71 / [addr] len
        // 0x132) clients. The two bounds are wire-identical: matching member
        // sub-helper lengths and read sequences (helper A = fixed 7 x (U32 +
        // U8); helper B = 2 floats + U32 count + count x (U32 + float + U32 +
        // U32 + U8 bit7)); the setup/body/cleanup helpers consume no wire at
        // either bound. The head is ReadCliRideTicket at both bounds. Name
        // corroborated as for the 3.4.0-3.4.2 variant (TC + WPP retail handler
        // + LFG_LIST opcode block).
        //
        // Differs from 3.4.0-3.4.2: the applicant status/comment 16-bit
        // MSB-first bit-field (Status 4 bits = U8_1 >> 4, Listed 1 bit = U8_1
        // bit3, comment length 8 bits = ((U8_1 & 0x07) << 5) | (U8_2 >> 3),
        // same WPP BitReader semantics) is read BEFORE the member loop, and the
        // comment string follows the member loop (still per applicant). The
        // member record is deeper than 3.4.0-3.4.2 (PG + 3xU32 + 2xU8 + 2
        // floats + pair count + 7 x (U32 + U8) + 2xU32 + pair vector + helper
        // B). Field roles beyond widths are unproven (the 3.4.3 member field
        // set differs from retail), so generic names are used. 3.4.4/3.4.5 use
        // opcode 0x4A000F and are separate deeper variants, deliberately NOT
        // registered here. No .pkt capture exists; deterministic round-trip
        // tests only.
        [Parser(Opcode.SMSG_LFG_LIST_APPLICANT_LIST_UPDATE, ClientVersionBuild.V3_4_3_51505, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgListApplicantListUpdate343(Packet packet)
        {
            ReadCliRideTicket(packet, "Ticket");
            var applicantCount = packet.ReadUInt32("ApplicantCount");
            packet.ReadUInt32("Result");

            for (var i = 0u; i < applicantCount; ++i)
            {
                ReadCliRideTicket(packet, i, "Ticket");
                packet.ReadPackedGuid128("Joiner", i);
                var memberCount = packet.ReadUInt32("MemberCount", i);

                packet.ResetBitReader();
                packet.ReadBitsE<LfgListApplicationStatus>("Status", 4, i);
                packet.ReadBit("Listed", i);
                var commentLength = packet.ReadBits(8);

                for (var j = 0u; j < memberCount; ++j)
                    ReadLfgListApplicantMember343(packet, i, j);

                packet.ReadWoWString("Comment", commentLength, i);
            }
        }

        // Applicant member (3.4.3): PG + 3xU32 + 2xU8 + 2 floats + U32
        // pairCount + 7 x (U32 + U8) (member helper A [addr] /
        // [addr], fixed count 7) + 2xU32 + pairCount x (U32 + U32) +
        // helper B ([addr] / [addr]: 2 floats + U32 count + count x
        // (U32 + float + U32 + U32 + U8 bit7)). Field roles beyond widths are
        // unproven.
        private static void ReadLfgListApplicantMember343(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadByte("UnkByte", idx);
            packet.ReadByte("UnkByte_1", idx);
            packet.ReadSingle("UnkSingle", idx);
            packet.ReadSingle("UnkSingle_1", idx);

            var pairCount = packet.ReadUInt32("PairCount", idx);
            for (var k = 0u; k < 7; ++k)
            {
                packet.ReadUInt32("UnkUInt32_3", idx, k);
                packet.ReadByte("UnkByte_2", idx, k);
            }

            packet.ReadUInt32("UnkUInt32_4", idx);
            packet.ReadUInt32("UnkUInt32_5", idx);
            for (var k = 0u; k < pairCount; ++k)
            {
                packet.ReadUInt32("PairField1", idx, k);
                packet.ReadUInt32("PairField2", idx, k);
            }

            packet.ReadSingle("UnkSingle_2", idx);
            packet.ReadSingle("UnkSingle_3", idx);
            var entryCount = packet.ReadUInt32("EntryCount", idx);
            for (var k = 0u; k < entryCount; ++k)
            {
                packet.ReadUInt32("EntryField1", idx, k);
                packet.ReadSingle("EntryField2", idx, k);
                packet.ReadUInt32("EntryField3", idx, k);
                packet.ReadUInt32("EntryField4", idx, k);
                packet.ResetBitReader();
                packet.ReadBit("EntryField5", idx, k);
            }
        }

        // SMSG_LFG_LIST_APPLICANT_LIST_UPDATE (0x4A000F) 3.4.4 variant.
        // Decoded from the shipped 3.4.4.59817 (case [addr], applicant
        // helper [addr] len 0x28c, head [addr] len 0x9a, member
        // sub-helpers [addr] len 0x5a / [addr] len 0x71 /
        // [addr] len 0x14a) and 3.4.4.61581 (case [addr], applicant
        // helper [addr] len 0x28c) clients. The two bounds are
        // **wire-identical**: identical applicant-helper read sequence and
        // matching sub-helper lengths AND immediates (helper A count 9, helper
        // B resize 0x1f5); the member setup 0x301, member resize 0x1c2 and
        // helper-B resize 0x1f5 consume no wire. The head is ReadCliRideTicket.
        // Name corroborated as for the other 3.4.x variants (TC + WPP retail
        // handler + LFG_LIST opcode block).
        //
        // Differs from 3.4.3: the member record is deeper. The applicant
        // status/comment 16-bit MSB-first bit-field (Status 4 / Listed 1 /
        // comment length 8, same WPP BitReader semantics) is read BEFORE the
        // member loop and the comment string follows it (per applicant), as in
        // 3.4.3. The member record is: PG + 3xU32 + 2xU8 + 2 floats (helper
        // 0x5a) + U32 + U32 pairCount + 9 x (U32 + U8) (helper A 0x71, count 9)
        // + 2xU8 + pairCount x (U32 + U32) + helper B 0x14a (2 floats + U32
        // count + count x (U32 + float + U32 + U32 + U8 + U8 bit7) - note TWO
        // trailing U8s, vs one in 3.4.3). Field roles beyond widths are
        // unproven, so generic names are used. This handler also covers 3.4.5:
        // the within-3.4.5 split is a code-organization difference, NOT a wire
        // difference. 63697 (driver [addr] len 0x28c) is normalized
        // wire-identical to 3.4.4 (identical applicant-driver read sequence).
        // 61815 (driver [addr] len 0x1d4) wraps the member tail (pairCount
        // + resize + helper A + 2xU8 + pair loop + helper B) in helper
        // [addr] len 0x106, which expands to the identical sequence
        // (helper A count 9 at [addr], helper B tail-call [addr] len
        // 0x14a resize 0x1f5) - the shorter 0x1d4 driver and the lower flat
        // read count (33 vs 42) are code-walk artifacts of the helper
        // indirection + tail-call, not a wire difference. Hence one handler
        // covers [V3_4_4_59817, +inf). No .pkt capture exists; deterministic
        // round-trip tests only.
        [Parser(Opcode.SMSG_LFG_LIST_APPLICANT_LIST_UPDATE, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleLfgListApplicantListUpdate344(Packet packet)
        {
            ReadCliRideTicket(packet, "Ticket");
            var applicantCount = packet.ReadUInt32("ApplicantCount");
            packet.ReadUInt32("Result");

            for (var i = 0u; i < applicantCount; ++i)
            {
                ReadCliRideTicket(packet, i, "Ticket");
                packet.ReadPackedGuid128("Joiner", i);
                var memberCount = packet.ReadUInt32("MemberCount", i);

                packet.ResetBitReader();
                packet.ReadBitsE<LfgListApplicationStatus>("Status", 4, i);
                packet.ReadBit("Listed", i);
                var commentLength = packet.ReadBits(8);

                for (var j = 0u; j < memberCount; ++j)
                    ReadLfgListApplicantMember344(packet, i, j);

                packet.ReadWoWString("Comment", commentLength, i);
            }
        }

        // Applicant member (3.4.4): PG + 3xU32 + 2xU8 + 2 floats (member helper
        // [addr] len 0x5a) + U32 + U32 pairCount + 9 x (U32 + U8) (member
        // helper A [addr] len 0x71, fixed count 9) + 2xU8 + pairCount x
        // (U32 + U32) + helper B [addr] len 0x14a (2 floats + U32 count +
        // count x (U32 + float + U32 + U32 + U8 + U8 bit7); the member resize
        // [addr] len 0x1c2 and helper-B resize [addr] len 0x1f5
        // consume no wire). Field roles beyond widths are unproven.
        private static void ReadLfgListApplicantMember344(Packet packet, params object[] idx)
        {
            packet.ReadPackedGuid128("Guid", idx);
            packet.ReadUInt32("UnkUInt32", idx);
            packet.ReadUInt32("UnkUInt32_1", idx);
            packet.ReadUInt32("UnkUInt32_2", idx);
            packet.ReadByte("UnkByte", idx);
            packet.ReadByte("UnkByte_1", idx);
            packet.ReadSingle("UnkSingle", idx);
            packet.ReadSingle("UnkSingle_1", idx);
            packet.ReadUInt32("UnkUInt32_3", idx);

            var pairCount = packet.ReadUInt32("PairCount", idx);
            for (var k = 0u; k < 9; ++k)
            {
                packet.ReadUInt32("UnkUInt32_4", idx, k);
                packet.ReadByte("UnkByte_2", idx, k);
            }

            packet.ReadByte("UnkByte_3", idx);
            packet.ReadByte("UnkByte_4", idx);
            for (var k = 0u; k < pairCount; ++k)
            {
                packet.ReadUInt32("PairField1", idx, k);
                packet.ReadUInt32("PairField2", idx, k);
            }

            packet.ReadSingle("UnkSingle_2", idx);
            packet.ReadSingle("UnkSingle_3", idx);
            var entryCount = packet.ReadUInt32("EntryCount", idx);
            for (var k = 0u; k < entryCount; ++k)
            {
                packet.ReadUInt32("EntryField1", idx, k);
                packet.ReadSingle("EntryField2", idx, k);
                packet.ReadUInt32("EntryField3", idx, k);
                packet.ReadUInt32("EntryField4", idx, k);
                packet.ReadByte("EntryField5", idx, k);
                packet.ResetBitReader();
                packet.ReadBit("EntryField6", idx, k);
            }
        }
    }
}
