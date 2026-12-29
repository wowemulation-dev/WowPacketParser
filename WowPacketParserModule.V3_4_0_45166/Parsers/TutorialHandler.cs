using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class TutorialHandler
    {
        [Parser(Opcode.SMSG_PLAYER_TUTORIAL_HIGHLIGHT_SPELL, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandlePlayerTutorialHighlightSpell(Packet packet)
        {
            packet.ReadUInt32("SpellID");
            var nameLength = packet.ReadBits("NameLength", 7);
            packet.ReadWoWString("Name", nameLength);
        }
    }
}
