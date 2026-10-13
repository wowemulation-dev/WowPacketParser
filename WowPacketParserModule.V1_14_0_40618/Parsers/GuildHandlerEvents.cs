using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class GuildHandlerEvents
    {
        // SMSG_GUILD_MOVED (0x29DA) — binary-verified 2026-10-11
        // (1.14.0.40618, builder 0x140bdd620, no sub-calls). No WPP parser
        // exists in the chain.
        //
        // Client read sequence: PackedGuid Guid, u8 NameLength,
        //   Name[NameLength]
        [Parser(Opcode.SMSG_GUILD_MOVED)]
        public static void HandleGuildMoved(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");
            var nameLength = packet.ReadByte("Name Length");
            packet.ReadWoWString("Name", nameLength);
        }
    }
}
