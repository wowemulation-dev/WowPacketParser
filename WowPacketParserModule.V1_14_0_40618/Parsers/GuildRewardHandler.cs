using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class GuildRewardHandler
    {
        // SMSG_GUILD_REWARD_LIST (0x29C0) — binary-verified 2026-10-11
        // (1.14.0.40618, builder 0x140bddb30 -> sub-parser 0x140be5450).
        // The 1.14.0 client reads the Version field as Time64; the inherited
        // V8_0_1 parser uses ReadTime (u32), desyncing by 4 bytes.
        //
        // Client read sequence: u64 Version, u32 RewardItemsCount, then per item
        //   u32 ItemID, u32 Unk4, u32 AchievementsRequiredCount, u64 RaceMask,
        //   u32 MinGuildLevel, u32 MinGuildRep, u64 Cost,
        //   AchievementsRequiredCount x u32 AchievementsRequired
        [Parser(Opcode.SMSG_GUILD_REWARD_LIST)]
        public static void HandleGuildRewardsList(Packet packet)
        {
            packet.ReadTime64("Version");

            var size = packet.ReadUInt32("RewardItemsCount");
            for (var i = 0u; i < size; ++i)
            {
                packet.ReadUInt32("ItemID", i);
                packet.ReadUInt32("Unk4", i);
                var achievementReqCount = packet.ReadInt32("AchievementsRequiredCount", i);
                packet.ReadUInt64("RaceMask", i);
                packet.ReadInt32("MinGuildLevel", i);
                packet.ReadInt32("MinGuildRep", i);
                packet.ReadInt64("Cost", i);

                for (var j = 0; j < achievementReqCount; ++j)
                    packet.ReadInt32("AchievementsRequired", i, j);
            }
        }
    }
}
