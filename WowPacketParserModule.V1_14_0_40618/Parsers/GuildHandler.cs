using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class GuildHandler
    {
        // SMSG_GUILD_CRITERIA_UPDATE (0x29C3) — binary-verified 2026-10-11
        // (1.14.0.40618, builder 0x140bdc120). The per-criterion timestamps are
        // Time64 in the 1.14.0 client. The inherited V6_0_2 parser reads them
        // with ReadTime (u32), which desyncs by 12 bytes per entry.
        //
        // Client read sequence: u32 ProgressCount, then per entry
        //   u32 CriteriaID, u64 DateCreated, u64 DateStarted, u64 DateUpdated,
        //   u64 Quantity, PackedGuid PlayerGUID, u32 Flags
        [Parser(Opcode.SMSG_GUILD_CRITERIA_UPDATE)]
        public static void HandleGuildCriteriaUpdate(Packet packet)
        {
            var count = packet.ReadUInt32("ProgressCount");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadInt32("CriteriaID", i);
                packet.ReadTime64("DateCreated", i);
                packet.ReadTime64("DateStarted", i);
                packet.ReadTime64("DateUpdated", i);
                packet.ReadUInt64("Quantity", i);
                packet.ReadPackedGuid128("PlayerGUID", i);
                packet.ReadInt32("Flags", i);
            }
        }
    }
}
