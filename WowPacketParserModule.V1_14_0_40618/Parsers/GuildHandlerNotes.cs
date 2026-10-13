using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class GuildHandlerNotes
    {
        // SMSG_GUILD_MEMBER_UPDATE_NOTE (0x29C9) — binary-verified 2026-10-11
        // (1.14.0.40618, builder 0x140bdd410). The 1.14.0 client uses a packed
        // ObjGuid and byte-aligned length/flag, not the classic bit-mask guid in
        // the base parser (which would desync immediately).
        //
        // Client read sequence: PackedGuid Guid, u8 NoteTextLength,
        //   u8 (bit7 IsPublic), NoteText[NoteTextLength]
        [Parser(Opcode.SMSG_GUILD_MEMBER_UPDATE_NOTE)]
        public static void HandleGuildMemberUpdateNote(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            var len = packet.ReadByte("Note Text Length");
            packet.ReadByte("IsPublic");
            packet.ReadWoWString("Note", len);
        }
    }
}
