using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class GuildRosterHandler
    {
        // SMSG_GUILD_ROSTER_UPDATE (0x29BC) — binary-verified 2026-10-11
        // (1.14.0.40618, builder 0x140bdddb0 -> per-item 0x140be5840).
        // No WPP parser exists in the chain. Field semantics are unknown; the
        // read sequence and the packed string-length block are verified.
        //
        // Per item: PackedGuid, u32 x5, (u32 x3) x2, u32, u8 x4, then a packed
        // block (6-bit len1, 8-bit len2, 8-bit len3, 2 bits) and 3 strings.
        [Parser(Opcode.SMSG_GUILD_ROSTER_UPDATE)]
        public static void HandleGuildRosterUpdate(Packet packet)
        {
            var count = packet.ReadUInt32("MemberCount");
            for (var i = 0u; i < count; ++i)
            {
                packet.ReadPackedGuid128("Guid", i);
                packet.ReadUInt32("Unk1", i);
                packet.ReadUInt32("Unk2", i);
                packet.ReadUInt32("Unk3", i);
                packet.ReadUInt32("Unk4", i);
                packet.ReadUInt32("Unk5", i);

                for (var j = 0; j < 2; ++j)
                {
                    packet.ReadUInt32("Unk6", i, j);
                    packet.ReadUInt32("Unk7", i, j);
                    packet.ReadUInt32("Unk8", i, j);
                }

                packet.ReadUInt32("Unk9", i);
                packet.ReadByte("Unk10", i);
                packet.ReadByte("Unk11", i);
                packet.ReadByte("Unk12", i);
                packet.ReadByte("Unk13", i);

                packet.ResetBitReader();
                var len1 = packet.ReadBits(6);
                var len2 = packet.ReadBits(8);
                var len3 = packet.ReadBits(8);
                packet.ReadBit("Unk14", i);
                packet.ReadBit("Unk15", i);
                packet.ResetBitReader();

                packet.ReadWoWString("Name1", len1, i);
                packet.ReadWoWString("Name2", len2, i);
                packet.ReadWoWString("Name3", len3, i);
            }
        }
    }
}
