using WowPacketParser.Misc;

namespace WowPacketParser.Enums.Version.V1_15_9_69722
{
    public static class Opcodes_1_15_9
    {
        public static BiDictionary<Opcode, int> Opcodes(Direction direction)
        {
            switch (direction)
            {
                case Direction.ClientToServer:
                    return ClientOpcodes;
                case Direction.ServerToClient:
                    return ServerOpcodes;
                default:
                    return MiscOpcodes;
            }
        }

        private static readonly BiDictionary<Opcode, int> ClientOpcodes = new()
        {

        };

        private static readonly BiDictionary<Opcode, int> ServerOpcodes = new()
        {
            { Opcode.SMSG_ALL_GUILD_ACHIEVEMENTS, 0x460000 },
            { Opcode.SMSG_GUILD_ACHIEVEMENT_DELETED, 0x46000D },
            { Opcode.SMSG_GUILD_ACHIEVEMENT_EARNED, 0x46000C },
            { Opcode.SMSG_GUILD_ACHIEVEMENT_MEMBERS, 0x46000F },
            { Opcode.SMSG_GUILD_BANK_LOG_QUERY_RESULTS, 0x460027 },
            { Opcode.SMSG_GUILD_BANK_QUERY_RESULTS, 0x460026 },
            { Opcode.SMSG_GUILD_BANK_REMAINING_WITHDRAW_MONEY, 0x460028 },
            { Opcode.SMSG_GUILD_BANK_TEXT_QUERY_RESULT, 0x46002B },
            { Opcode.SMSG_GUILD_CHALLENGE_COMPLETED, 0x46001B },
            { Opcode.SMSG_GUILD_CHALLENGE_UPDATE, 0x46001A },
            { Opcode.SMSG_GUILD_CHANGE_NAME_RESULT, 0x460025 },
            { Opcode.SMSG_GUILD_COMMAND_RESULT, 0x460002 },
            { Opcode.SMSG_GUILD_CRITERIA_DELETED, 0x46000E },
            { Opcode.SMSG_GUILD_CRITERIA_UPDATE, 0x46000B },
            { Opcode.SMSG_GUILD_EVENT_BANK_CONTENTS_CHANGED, 0x460040 },
            { Opcode.SMSG_GUILD_EVENT_BANK_MONEY_CHANGED, 0x46003F },
            { Opcode.SMSG_GUILD_EVENT_DISBANDED, 0x460035 },
            { Opcode.SMSG_GUILD_EVENT_LOG_QUERY_RESULTS, 0x46002A },
            { Opcode.SMSG_GUILD_EVENT_MOTD, 0x460036 },
            { Opcode.SMSG_GUILD_EVENT_NEW_LEADER, 0x460034 },
            { Opcode.SMSG_GUILD_EVENT_PLAYER_JOINED, 0x460032 },
            { Opcode.SMSG_GUILD_EVENT_PLAYER_LEFT, 0x460033 },
            { Opcode.SMSG_GUILD_EVENT_PRESENCE_CHANGE, 0x460037 },
            { Opcode.SMSG_GUILD_EVENT_RANKS_UPDATED, 0x460039 },
            { Opcode.SMSG_GUILD_EVENT_RANK_CHANGED, 0x46003A },
            { Opcode.SMSG_GUILD_EVENT_STATUS_CHANGE, 0x460038 },
            { Opcode.SMSG_GUILD_EVENT_TAB_ADDED, 0x46003B },
            { Opcode.SMSG_GUILD_EVENT_TAB_DELETED, 0x46003C },
            { Opcode.SMSG_GUILD_EVENT_TAB_MODIFIED, 0x46003D },
            { Opcode.SMSG_GUILD_EVENT_TAB_TEXT_CHANGED, 0x46003E },
            { Opcode.SMSG_GUILD_FLAGGED_FOR_RENAME, 0x460024 },
            { Opcode.SMSG_GUILD_HARDCORE_MEMBER_DEATH, 0x460004 },
            { Opcode.SMSG_GUILD_INVITE, 0x460012 },
            { Opcode.SMSG_GUILD_INVITE_DECLINED, 0x460030 },
            { Opcode.SMSG_GUILD_INVITE_EXPIRED, 0x460031 },
            { Opcode.SMSG_GUILD_ITEM_LOOTED_NOTIFY, 0x46001C },
            { Opcode.SMSG_GUILD_KNOWN_RECIPES, 0x460006 },
            { Opcode.SMSG_GUILD_MEMBERS_WITH_RECIPE, 0x460007 },
            { Opcode.SMSG_GUILD_MEMBER_DAILY_RESET, 0x46002C },
            { Opcode.SMSG_GUILD_MEMBER_RECIPES, 0x460005 },
            { Opcode.SMSG_GUILD_MEMBER_UPDATE_NOTE, 0x460011 },
            { Opcode.SMSG_GUILD_MOVED, 0x460022 },
            { Opcode.SMSG_GUILD_MOVE_STARTING, 0x460021 },
            { Opcode.SMSG_GUILD_NAME_CHANGED, 0x460023 },
            { Opcode.SMSG_GUILD_NEWS, 0x460009 },
            { Opcode.SMSG_GUILD_NEWS_DELETED, 0x46000A },
            { Opcode.SMSG_GUILD_PARTY_STATE, 0x460013 },
            { Opcode.SMSG_GUILD_PERMISSIONS_QUERY_RESULTS, 0x460029 },
            { Opcode.SMSG_GUILD_RANKS, 0x460010 },
            { Opcode.SMSG_GUILD_RENAME_NAME_CHECK, 0x460044 },
            { Opcode.SMSG_GUILD_RENAME_REFUND_RESULT, 0x460046 },
            { Opcode.SMSG_GUILD_RENAME_REQUESTED_RESULT, 0x460045 },
            { Opcode.SMSG_GUILD_RENAME_STATUS_UPDATE, 0x460043 },
            { Opcode.SMSG_GUILD_REPUTATION_REACTION_CHANGED, 0x460014 },
            { Opcode.SMSG_GUILD_RESET, 0x460020 },
            { Opcode.SMSG_GUILD_REWARD_LIST, 0x460008 },
            { Opcode.SMSG_GUILD_ROSTER, 0x460003 },
            { Opcode.SMSG_GUILD_SEND_RANK_CHANGE, 0x460001 },
            { Opcode.SMSG_PETITION_RENAME_GUILD_RESPONSE, 0x460042 },
            { Opcode.SMSG_PLAYER_SAVE_GUILD_EMBLEM, 0x460041 },
            { Opcode.SMSG_QUERY_GUILD_FOLLOW_INFO_RESPONSE, 0x46002F },
            { Opcode.SMSG_QUERY_GUILD_INFO_RESPONSE, 0x46002D },
            { Opcode.SMSG_QUERY_REALM_GUILD_MASTER_INFO_RESPONSE, 0x46002E },
        };

        private static readonly BiDictionary<Opcode, int> MiscOpcodes = new();
    }
}
