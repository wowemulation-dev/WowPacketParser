using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class GmPlayerInfoHandler
    {
        // SMSG_GM_PLAYER_INFO (0x3006) — binary-verified 2026-10-11
        // (1.14.0.40618, builder 0x140c23410 -> 0x140c279e0). No WPP parser
        // exists in any module; field semantics are unknown, the read sequence
        // and packed string-length widths are verified.
        //
        // Client: PackedGuid, u32 x12, then a packed block over 5 bytes
        // carrying four string lengths of 6 / 7 / 11 / 11 bits (MSB-first),
        // then the four strings.
        [Parser(Opcode.SMSG_GM_PLAYER_INFO)]
        public static void HandleGmPlayerInfo(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");

            for (var i = 0; i < 12; ++i)
                packet.ReadUInt32("Unk", i);

            packet.ResetBitReader();
            var len1 = packet.ReadBits(6);
            var len2 = packet.ReadBits(7);
            var len3 = packet.ReadBits(11);
            var len4 = packet.ReadBits(11);
            packet.ResetBitReader();

            packet.ReadWoWString("Name1", len1);
            packet.ReadWoWString("Name2", len2);
            packet.ReadWoWString("Name3", len3);
            packet.ReadWoWString("Name4", len4);
        }
    }
}
