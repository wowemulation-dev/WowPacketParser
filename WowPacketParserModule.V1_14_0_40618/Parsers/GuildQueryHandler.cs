using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class GuildQueryHandler
    {
        // SMSG_QUERY_GUILD_INFO_RESPONSE (0x29E5) — binary-verified 2026-10-11
        // (1.14.0.40618, builder 0x140bde450 -> sub-parser 0x140be62b0).
        // The client reads GuildGuid + PlayerGUID before the flag byte. The
        // inherited V1_13_2 parser reads only GuildGuid, so it desyncs by one
        // packed guid. (V8_0_1 has the PlayerGUID read but keyed to build
        // V8_1_0_28724, which is not selected for 1.14.0.)
        //
        // Client read sequence: PackedGuid GuildGuid, PackedGuid PlayerGUID,
        //   u8 (bit7 HasData), then the conditional guild block.
        [Parser(Opcode.SMSG_QUERY_GUILD_INFO_RESPONSE)]
        public static void HandleGuildQueryResponse(Packet packet)
        {
            packet.ReadPackedGuid128("GuildGuid");
            packet.ReadPackedGuid128("PlayerGUID");

            var hasData = packet.ReadBit("HasData");
            if (!hasData)
                return;

            packet.ReadPackedGuid128("GuildGUID");
            packet.ReadInt32("VirtualRealmAddress");
            var rankCount = packet.ReadInt32("RankCount");
            packet.ReadInt32("EmblemColor");
            packet.ReadInt32("EmblemStyle");
            packet.ReadInt32("BorderColor");
            packet.ReadInt32("BorderStyle");
            packet.ReadInt32("BackgroundColor");

            packet.ResetBitReader();
            var nameLen = packet.ReadBits(7);

            for (var i = 0; i < rankCount; ++i)
            {
                packet.ReadInt32("RankID", i);
                packet.ReadInt32("RankOrder", i);

                packet.ResetBitReader();
                var rankNameLen = packet.ReadBits(7);
                packet.ReadWoWString("RankName", rankNameLen, i);
            }

            packet.ReadWoWString("GuildName", nameLen);
        }
    }
}
