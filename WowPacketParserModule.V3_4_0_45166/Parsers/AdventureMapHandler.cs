using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class AdventureMapHandler
    {
        [Parser(Opcode.SMSG_PLAYER_IS_ADVENTURE_MAP_POI_VALID, ClientVersionBuild.V3_4_4_59817)]
        public static void HandlePlayerIsAdventureMapPOIValid(Packet packet)
        {
            packet.ReadInt32("AdventureMapPoiID");
            packet.ResetBitReader();
            packet.ReadBit("IsVisible");
        }

        [Parser(Opcode.CMSG_CHECK_IS_ADVENTURE_MAP_POI_VALID, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleCheckIsAdventureMapPOIValid(Packet packet)
        {
            packet.ReadUInt32("AdventureMapPoiID");
        }

        public static void ReadAdventureJournalEntry(Packet packet, params object[] indexes)
        {
            packet.ReadInt32("AdventureJournalID", indexes);
            packet.ReadInt32("Priority", indexes);
        }

        [Parser(Opcode.SMSG_ADVENTURE_JOURNAL_DATA_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleAdventureJournalDataResponse(Packet packet)
        {
            packet.ReadBit("OnLevelUp");
            var entryCount = packet.ReadUInt32("NumEntries");
            for (var i = 0u; i < entryCount; ++i)
                ReadAdventureJournalEntry(packet, "AdventureJournalEntry", i);
        }
    }
}
