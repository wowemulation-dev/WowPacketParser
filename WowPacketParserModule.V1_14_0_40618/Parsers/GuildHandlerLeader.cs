using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class GuildHandlerLeader
    {
        // SMSG_GUILD_EVENT_NEW_LEADER (0x29EC) — binary-verified 2026-10-11
        // (1.14.0.40618, builder 0x140bdc4c0, no sub-calls). No WPP parser in
        // the chain.
        //
        // Client bit layout (two leading bytes read as a bit field, then
        // byte-aligned records):
        //   bit7        = flag
        //   bits 6..1   = Name1 length (6 bits)
        //   bit0 + b1 bits 7..3 = Name2 length (6 bits)
        //   PackedGuid Guid1, u32 Unk1, PackedGuid Guid2, u32 Unk2,
        //   Name1[Name1 length], Name2[Name2 length]
        [Parser(Opcode.SMSG_GUILD_EVENT_NEW_LEADER)]
        public static void HandleGuildEventNewLeader(Packet packet)
        {
            packet.ResetBitReader();
            packet.ReadBit("Unk");
            var name1Length = packet.ReadBits(6);
            var name2Length = packet.ReadBits(6);
            packet.ResetBitReader();

            packet.ReadPackedGuid128("Guid1");
            packet.ReadUInt32("Unk1");
            packet.ReadPackedGuid128("Guid2");
            packet.ReadUInt32("Unk2");

            packet.ReadWoWString("Name1", name1Length);
            packet.ReadWoWString("Name2", name2Length);
        }
    }
}
