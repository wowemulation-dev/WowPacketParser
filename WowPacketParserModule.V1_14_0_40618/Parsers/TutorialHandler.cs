using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V1_14_0_40618.Parsers
{
    public static class TutorialHandler
    {
        // SMSG_PLAYER_TUTORIAL_HIGHLIGHT_SPELL (0x300E) — binary-verified
        // 2026-10-11 (1.14.0.40618, builder 0x140c23620, no sub-calls). No WPP
        // parser exists in the chain.
        //
        // Client read sequence: u32 SpellID, u8 (7-bit Name length in `>>1 & 0x7f`),
        //   Name[Name length]
        [Parser(Opcode.SMSG_PLAYER_TUTORIAL_HIGHLIGHT_SPELL)]
        public static void HandlePlayerTutorialHighlightSpell(Packet packet)
        {
            packet.ReadUInt32("SpellID");

            var nameLength = packet.ReadBits(7);
            packet.ReadWoWString("Name", nameLength);
        }
    }
}
