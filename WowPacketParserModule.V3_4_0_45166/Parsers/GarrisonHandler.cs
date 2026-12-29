using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V3_4_0_45166.Parsers
{
    public static class GarrisonHandler
    {
        private static bool IsBefore341()
        {
            // 3.4.0.47168 and 3.4.0.47659 shipped after 3.4.1.47014 numerically
            // while keeping the older 3.4.0 schema.
            return ClientVersion.Build == ClientVersionBuild.V3_4_0_47168 ||
                   (int)ClientVersion.Build == 47659 ||
                   ClientVersion.RemovedInVersion(ClientVersionBuild.V3_4_1_47014);
        }

        private static void ReadGarrisonShipment(Packet packet, params object[] indexes)
        {
            packet.ReadInt64("ShipmentRecID", indexes);
            packet.ReadInt64("ShipmentID", indexes);
            packet.ReadInt64("AssignedFollowerDbID", indexes);
            packet.ReadTime64("CreationTime", indexes);
            packet.ReadInt32("ShipmentDuration", indexes);
            packet.ReadInt32("BuildingType", indexes);
        }

        [Parser(Opcode.CMSG_ADVENTURE_MAP_START_QUEST, ClientVersionBuild.V3_4_4_59817)]
        public static void HandleAdventureMapStartQuest(Packet packet)
        {
            packet.ReadInt32<QuestId>("QuestID");
        }

        [Parser(Opcode.SMSG_OPEN_SHIPMENT_NPC_FROM_GOSSIP, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleOpenShipmentNPCFromGossip(Packet packet)
        {
            packet.ReadPackedGuid128("NpcGUID");
            packet.ReadUInt32("CharShipmentContainerID");
        }

        [Parser(Opcode.SMSG_GET_SHIPMENT_INFO_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleGetShipmentInfoResponse(Packet packet)
        {
            packet.ReadBit("Success");
            packet.ReadInt32("ShipmentID");
            packet.ReadInt32("MaxShipments");
            var characterShipmentCount = packet.ReadInt32("CharacterShipmentCount");
            packet.ReadInt32("PlotInstanceID");

            for (int i = 0; i < characterShipmentCount; i++)
                ReadGarrisonShipment(packet, i);
        }

        [Parser(Opcode.SMSG_OPEN_SHIPMENT_NPC_RESULT, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleOpenShipmentNPCResult(Packet packet)
        {
            packet.ReadBit("Success");
            if (!IsBefore341())
                packet.ReadPackedGuid128("NpcGUID");
            packet.ReadUInt32("CharShipmentContainerID");
        }

        [Parser(Opcode.SMSG_CREATE_SHIPMENT_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        [Parser(Opcode.SMSG_COMPLETE_SHIPMENT_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleCreateOrCompleteShipmentResponse(Packet packet)
        {
            packet.ReadToEnd();
        }

        [Parser(Opcode.SMSG_GET_SHIPMENTS_OF_TYPE_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        [Parser(Opcode.SMSG_GET_LANDING_PAGE_SHIPMENTS_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleGetShipmentsResponse(Packet packet)
        {
            packet.ReadUInt32("UnkUInt32");
            var shipmentsCount = packet.ReadUInt32("ShipmentsCount");
            for (uint i = 0; i < shipmentsCount; i++)
                ReadGarrisonShipment(packet, "Shipment", i);
        }

        [Parser(Opcode.SMSG_REPLACE_TROPHY_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleReplaceTrophyResponse(Packet packet)
        {
            packet.ReadBit("Success");
        }

        [Parser(Opcode.SMSG_GET_TROPHY_LIST_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleGetTrophyListResponse(Packet packet)
        {
            packet.ReadBit("Success");
            var trophyCount = packet.ReadInt32("TrophyCount");
            for (int i = 0; i < trophyCount; i++)
            {
                packet.ReadInt32("TrophyID", i);
                packet.ReadUInt32E<TrophyLockCode>("LockCode", i);
                packet.ReadInt32("AchievementRequired", i);
            }
        }

        [Parser(Opcode.SMSG_GET_SELECTED_TROPHY_ID_RESPONSE, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleGetSelectedTrophyIDResponse(Packet packet)
        {
            packet.ResetBitReader();
            packet.ReadBit("Success");
            packet.ReadInt32("TrophyID");
        }

        [Parser(Opcode.SMSG_COVENANT_RENOWN_OPEN_NPC, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleGarrisonCovenantRenownOpenNpc(Packet packet)
        {
            packet.ReadPackedGuid128("NpcGUID");
            packet.ResetBitReader();
            packet.ReadBit("CatchupState");
        }

        [Parser(Opcode.SMSG_OPEN_ANIMA_DIVERSION_UI, ClientBranch.WotLK, ClientVersionBuild.V3_4_0_45166)]
        public static void HandleAnimaOpenUI(Packet packet)
        {
            packet.ReadPackedGuid128("GUID");
            packet.ReadInt32("UiMapID");
            packet.ReadInt32("GarrTalentTreeID");
        }
    }
}
