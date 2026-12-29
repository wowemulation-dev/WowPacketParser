using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class IslandHandler
    {
        [Parser(Opcode.SMSG_ISLAND_AZERITE_GAIN, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleIslandAzeriteGain(Packet packet)
        {
            packet.ReadInt32("Gain");
            packet.ReadPackedGuid128("PlayerGuid");
            packet.ReadPackedGuid128("SourceGuid");
            packet.ReadInt32("SourceID");
        }

        [Parser(Opcode.SMSG_ISLAND_COMPLETE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleIslandComplete(Packet packet)
        {
            packet.ReadInt32("MapID");
            packet.ReadInt32("Winner");
            var playerCount = packet.ReadUInt32("GroupTeamSize");
            for (var i = 0u; i < playerCount; ++i)
                CharacterHandler.ReadPlayerModelDisplayInfo(packet, "DisplayInfo", i);
        }
    }
}
