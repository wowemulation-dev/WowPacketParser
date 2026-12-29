using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParser.Proto;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class QuestHandler
    {
        // SMSG_QUEST_PUSH_RESULT (0x2A90) — binary-verified 2026-10-11
        // (1.14.0.40618, builder [addr]). The client reads
        // PackedGuid, u8 Result, a 9-bit title length, then the title. The
        // inherited V9_0_1 parser gates the title on AddedInVersion(V9_1_5_40772)
        // — false for build 40618 (40618 < 40772) — so it would leave the
        // title unconsumed. The 1.14.0 client always sends it.
        //
        // Client read sequence: PackedGuid SenderGUID, u8 Result,
        //   u16/9-bit QuestTitle length, QuestTitle
        [Parser(Opcode.SMSG_QUEST_PUSH_RESULT)]
        public static void HandleQuestPushResult(Packet packet)
        {
            packet.ReadPackedGuid128("SenderGUID");
            packet.ReadByte("Result");

            var titleLength = packet.ReadBits(9);
            packet.ReadWoWString("QuestTitle", titleLength);
        }

        [Parser(Opcode.SMSG_QUEST_COMPLETION_NPC_RESPONSE)]
        public static void HandleQuestCompletionNPCResponse(Packet packet)
        {
            var count = packet.ReadUInt32("QuestCompletionNPCsCount");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadInt32<QuestId>("QuestID", i);
                var npcCount = packet.ReadUInt32("NpcCount", i);
                for (var j = 0u; j < npcCount; ++j)
                    packet.ReadUInt32("Npc", i, j);
            }
        }

        [Parser(Opcode.SMSG_QUEST_UPDATE_ADD_CREDIT)]
        public static void HandleQuestUpdateAddCredit(Packet packet)
        {
            var addCredit = packet.Holder.QuestAddKillCredit = new();
            addCredit.Victim = packet.ReadPackedGuid128("VictimGUID");
            addCredit.QuestId = (uint)packet.ReadInt32<QuestId>("QuestID");
            addCredit.KillCredit = (uint)packet.ReadInt32("ObjectID");
            addCredit.Count = packet.ReadUInt16("Count");
            addCredit.RequiredCount = packet.ReadUInt16("Required");
            packet.ReadByte("ObjectiveType");
        }

        [Parser(Opcode.SMSG_QUEST_GIVER_QUEST_COMPLETE)]
        public static void HandleQuestGiverQuestComplete(Packet packet)
        {
            var questComplete = packet.Holder.QuestGiverQuestComplete = new();
            questComplete.QuestId = (uint)packet.ReadInt32<QuestId>("QuestId");
            packet.ReadInt32("XpReward");
            packet.ReadInt64("MoneyReward");
            packet.ReadInt32("SkillLineIDReward");
            packet.ReadInt32("NumSkillUpsReward");

            packet.ResetBitReader();
            packet.ReadBit("UseQuestReward");
            packet.ReadBit("LaunchGossip");
            packet.ReadBit("LaunchQuest");
            packet.ReadBit("HideChatMessage");

            Substructures.ItemHandler.ReadItemInstance(packet, "ItemReward");
        }

        [Parser(Opcode.SMSG_IS_QUEST_COMPLETE_RESPONSE)]
        public static void HandleIsQuestCompleteResponse(Packet packet)
        {
            packet.ReadInt32<QuestId>("QuestID");
            packet.ReadBit("IsComplete");
        }

        [Parser(Opcode.SMSG_QUEST_GIVER_INVALID_QUEST)]
        public static void HandleQuestGiverInvalidQuest(Packet packet)
        {
            packet.ReadUInt32E<QuestReasonTypeWoD>("Reason");
            packet.ReadInt32("ContributionRewardID");

            packet.ResetBitReader();
            packet.ReadBit("SendErrorMessage");
            var len = packet.ReadBits(9);
            packet.ReadWoWString("ReasonText", len);
        }

        [Parser(Opcode.SMSG_QUEST_CONFIRM_ACCEPT)]
        public static void HandleQuestConfirmAccept(Packet packet)
        {
            packet.ReadInt32<QuestId>("QuestID");
            packet.ReadPackedGuid128("InitiatedBy");
            var len = packet.ReadBits(10);
            packet.ReadWoWString("QuestTitle", len);
        }

        [Parser(Opcode.SMSG_QUEST_GIVER_STATUS)]
        public static void HandleQuestgiverStatus(Packet packet)
        {
            packet.ReadPackedGuid128("QuestGiverGUID");
            packet.ReadUInt32E<QuestGiverStatus4x>("Status");
        }

        [Parser(Opcode.SMSG_QUEST_GIVER_STATUS_MULTIPLE)]
        public static void HandleQuestgiverStatusMultiple(Packet packet)
        {
            var count = packet.ReadUInt32("QuestGiverStatusCount");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadPackedGuid128("Guid", i);
                packet.ReadUInt32E<QuestGiverStatus4x>("Status", i);
            }
        }

        [Parser(Opcode.SMSG_QUEST_GIVER_QUEST_LIST_MESSAGE)]
        public static void HandleQuestgiverQuestList(Packet packet)
        {
            packet.ReadPackedGuid128("QuestGiverGUID");
            packet.ReadUInt32("GreetEmoteDelay");
            packet.ReadUInt32("GreetEmoteType");

            var count = packet.ReadUInt32("GossipQuestsCount");
            packet.ResetBitReader();
            var greetingLen = packet.ReadBits(11);

            for (var i = 0u; i < count; ++i)
                NpcHandler.ReadGossipQuestTextData1140(packet, i, "GossipQuests");

            packet.ReadWoWString("Greeting", greetingLen);
        }
    }
}
